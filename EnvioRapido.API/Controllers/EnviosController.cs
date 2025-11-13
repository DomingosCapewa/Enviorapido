using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using EnvioRapido.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using EnvioRapido.Application.Interfaces;
using EnvioRapido.Infrastructure.Persistence;
using EnvioRapido.Infrastructure.Repositories;

namespace EnvioRapido.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api")]
    public class EnviosController : ControllerBase

    {
    private readonly IEnvioRepository _envioRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IShipmentCalculatorService _shipmentService;
    private readonly IcepApiService _cepService;
    private readonly IRepository<Domain.Models.Frete> _freteRepository;
    private readonly IUsuarioRepository _usuarioRepository;

        public EnviosController(IEnvioRepository envioRepository, IUnitOfWork unitOfWork, IShipmentCalculatorService shipmentService, IcepApiService cepService, IRepository<Domain.Models.Frete> freteRepository, IUsuarioRepository usuarioRepository)
        {
            _envioRepository = envioRepository;
            _unitOfWork = unitOfWork;
            _shipmentService = shipmentService;
            _cepService = cepService;
            _freteRepository = freteRepository;
            _usuarioRepository = usuarioRepository;
        }

        [HttpPost("envios")]
    public async Task<IActionResult> Calculate([FromBody] EnviosDTO entrada, CancellationToken ct)
        {
            if (entrada is null)
                return BadRequest("Requisição inválida.");
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(entrada.NomeRemetente)) missing.Add(nameof(entrada.NomeRemetente));
            if (string.IsNullOrWhiteSpace(entrada.CepOrigem)) missing.Add(nameof(entrada.CepOrigem));
            if (string.IsNullOrWhiteSpace(entrada.CepDestino)) missing.Add(nameof(entrada.CepDestino));
            if (entrada.AlturaCaixa <= 0) missing.Add(nameof(entrada.AlturaCaixa));
            if (entrada.LarguraCaixa <= 0) missing.Add(nameof(entrada.LarguraCaixa));
            if (entrada.ComprimentoCaixa <= 0) missing.Add(nameof(entrada.ComprimentoCaixa));
            if (entrada.Peso <= 0) missing.Add(nameof(entrada.Peso));

            if (missing.Count > 0)
                return BadRequest(new { Message = "Campos obrigatórios ausentes ou inválidos.", Missing = missing });
            var origem = await _cepService.GetAddressByCepAsync(entrada.CepOrigem);
            if (origem == null)
                return BadRequest(new { Message = "CEP de origem inválido." });

            var destino = await _cepService.GetAddressByCepAsync(entrada.CepDestino);
            if (destino == null)
                return BadRequest(new { Message = "CEP de destino inválido." });
            try
            {
                var envio = new EnvioRapido.Domain.Models.Envio
                {
                    NomeRemetente = entrada.NomeRemetente,
                    Endereco = entrada.Endereco,
                    CepOrigem = origem.Cep ?? entrada.CepOrigem,
                    CepDestino = destino.Cep ?? entrada.CepDestino,
                    AlturaCaixa = (int)Math.Ceiling(entrada.AlturaCaixa),
                    LarguraCaixa = (int)Math.Ceiling(entrada.LarguraCaixa),
                    ComprimentoCaixa = (int)Math.Ceiling(entrada.ComprimentoCaixa),
                };

                // Resolve current user from JWT - try multiple common claim types (sub, nameidentifier, name, email, unique_name)
                string? email = User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User?.FindFirst(ClaimTypes.Name)?.Value
                    ?? User?.FindFirst("email")?.Value
                    ?? User?.FindFirst("unique_name")?.Value
                    ?? User?.Identity?.Name;
                if (string.IsNullOrWhiteSpace(email))
                {
                    return Unauthorized(new { Message = "Usuário não identificado no token." });
                }

                var usuario = await _usuarioRepository.FindByEmailAsync(email, ct);
                if (usuario == null)
                {
                    return Unauthorized(new { Message = "Usuário não encontrado." });
                }

                envio.UsuarioId = usuario.Id;

                var req = new ShipmentCalculateRequestDTO
                {
                    From = new Address { PostalCode = entrada.CepOrigem },
                    To = new Address { PostalCode = entrada.CepDestino },
                    Package = new Package
                    {
                        Height = (decimal)entrada.AlturaCaixa,
                        Width = (decimal)entrada.LarguraCaixa,
                        Length = (decimal)entrada.ComprimentoCaixa,
                        Weight = entrada.Peso
                    }
                };

                var result = await _shipmentService.CalculateAsync(req, ct);
                if (!result.Success)
                {
                    return StatusCode(result.ErrorCode == "RATE_LIMITED" ? 429 : result.ErrorCode == "UNAUTHORIZED" ? 401 : 400, result);
                }

                decimal valorPac = 0m; int prazoPac = 0;
                decimal valorSedex = 0m; int prazoSedex = 0;
                if (result.Offers != null)
                {
                    foreach (var offer in result.Offers)
                    {
                        var name = (offer.Name ?? string.Empty).ToUpperInvariant();
                        var svc = (offer.ServiceType ?? string.Empty).ToUpperInvariant();
                        if ((name.Contains("PAC") || svc.Contains("PAC")) && offer.Price.HasValue)
                        {
                            valorPac = offer.Price.Value;
                            prazoPac = offer.DeliveryTime ?? offer.DeliveryRangeMin ?? 0;
                        }
                        else if ((name.Contains("SEDEX") || svc.Contains("SEDEX")) && offer.Price.HasValue)
                        {
                            valorSedex = offer.Price.Value;
                            prazoSedex = offer.DeliveryTime ?? offer.DeliveryRangeMin ?? 0;
                        }
            
                        if (valorPac == 0m && valorSedex == 0m && offer.Price.HasValue)
                        {
                            valorPac = offer.Price.Value;
                            prazoPac = offer.DeliveryTime ?? offer.DeliveryRangeMin ?? 0;
                        }
                    }
                }

                var frete = new EnvioRapido.Domain.Models.Frete
                {
                    ValorPAC = valorPac,
                    PrazoPAC = prazoPac,
                    ValorSEDEX = valorSedex,
                    PrazoSEDEX = prazoSedex
                };

                await _freteRepository.AddAsync(frete);

                envio.Frete = frete;
                await _envioRepository.AddAsync(envio);
                await _unitOfWork.SaveChangesAsync(ct);
                var freteResponse = new
                {
                    valorPAC = frete.ValorPAC.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    prazoPAC = frete.PrazoPAC.ToString(),
                    valorSEDEX = frete.ValorSEDEX.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    prazoSEDEX = frete.PrazoSEDEX.ToString()
                };

                var response = new
                {
                    nomeRemetente = envio.NomeRemetente,
                    cepOrigem = envio.CepOrigem,
                    cepDestino = envio.CepDestino,
                    frete = freteResponse,
                    mensagem = "Cálculo de frete realizado com sucesso"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message;
                var inner2 = ex.InnerException?.InnerException?.Message;
                var details = new { Exception = ex.Message, Inner = inner, Inner2 = inner2 };
                return BadRequest(new { Message = "Erro ao processar o envio.", Details = details });
            }
        }

        [HttpGet("envios")]
        public async Task<IActionResult> PegarTodosEnvios()
        {
            var envios = await _envioRepository.Query()
                .AsNoTracking()
                .Include(e => e.Frete)
                .Include(e => e.Usuario)
                .ToListAsync();

            return Ok(envios);
           
        }

        [HttpGet("envios/{id}")]
        public async Task<IActionResult> GetEnvio(int id, CancellationToken ct)
        {
            var envio = await _envioRepository.Query()
                .AsNoTracking()
                .Include(e => e.Frete)
                .Include(e => e.Usuario)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (envio == null)
                return NotFound(new { Message = "Envio não encontrado." });

            // resolve current user to ensure access
            string? email = User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst(ClaimTypes.Name)?.Value
                ?? User?.FindFirst("email")?.Value
                ?? User?.FindFirst("unique_name")?.Value
                ?? User?.Identity?.Name;

            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { Message = "Usuário não identificado no token." });

            var usuario = await _usuarioRepository.FindByEmailAsync(email, ct);
            if (usuario == null)
                return Unauthorized(new { Message = "Usuário não encontrado." });

            if (envio.UsuarioId != usuario.Id)
                return Forbid();

            var frete = envio.Frete;
            var freteResponse = frete == null ? null : new
            {
                valorPAC = frete.ValorPAC.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                prazoPAC = frete.PrazoPAC.ToString(),
                valorSEDEX = frete.ValorSEDEX.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                prazoSEDEX = frete.PrazoSEDEX.ToString()
            };

            var response = new
            {
                nomeRemetente = envio.NomeRemetente,
                endereco = envio.Endereco,
                cepOrigem = envio.CepOrigem,
                cepDestino = envio.CepDestino,
                larguraCaixa = envio.LarguraCaixa,
                alturaCaixa = envio.AlturaCaixa,
                comprimentoCaixa = envio.ComprimentoCaixa,
                dataEnvio = envio.DataEnvio,
                usuarioId = envio.UsuarioId,
                frete = freteResponse
            };

            return Ok(response);
        }
    }
}
