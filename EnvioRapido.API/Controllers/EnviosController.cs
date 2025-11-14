using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

using EnvioRapido.Application.DTOs;
using AutoMapper;

using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;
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
    private readonly ICalculoEnvioService _calculoEnvioService;
    private readonly IcepApiService _cepService;
    private readonly IRepository<Frete> _freteRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ILogger<EnviosController> _logger;
    private readonly IMapper _mapper;

        public EnviosController(IEnvioRepository envioRepository, IUnitOfWork unitOfWork, ICalculoEnvioService calculoEnvioService, IcepApiService cepService, IRepository<Frete> freteRepository, IUsuarioRepository usuarioRepository, ILogger<EnviosController> logger, IMapper mapper)
        {
            _envioRepository = envioRepository;
            _unitOfWork = unitOfWork;
            _calculoEnvioService = calculoEnvioService;
            _cepService = cepService;
            _freteRepository = freteRepository;
            _usuarioRepository = usuarioRepository;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpPost("envios")]
        public async Task<IActionResult> Calculate([FromBody] EnviosDTO entrada, CancellationToken ct)
        {
            if (entrada is null)
                return BadRequest("Requisição inválida.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var origemResult = await _cepService.GetAddressByCepAsync(entrada.CepOrigem);
            if (origemResult == null)
                return StatusCode(500, new ErrorResponse { Message = "Erro inesperado ao consultar o CEP de origem." });
            if (origemResult.IsInvalid || origemResult.IsNotFound)
                return BadRequest(new ErrorResponse { Message = "CEP de origem inválido." });
            if (!origemResult.Success)
                return StatusCode(502, new ErrorResponse { Message = origemResult.Message ?? "Erro ao consultar serviço de CEP." });

            var destinoResult = await _cepService.GetAddressByCepAsync(entrada.CepDestino);
            if (destinoResult == null)
                return StatusCode(500, new ErrorResponse { Message = "Erro inesperado ao consultar o CEP de destino." });
            if (destinoResult.IsInvalid || destinoResult.IsNotFound)
                return BadRequest(new ErrorResponse { Message = "CEP de destino inválido." });
            if (!destinoResult.Success)
                return StatusCode(502, new ErrorResponse { Message = destinoResult.Message ?? "Erro ao consultar serviço de CEP." });
            try
            {
                    var envio = _mapper.Map<Envio>(entrada);
                    envio.CepOrigem = origemResult.Cep?.Cep ?? entrada.CepOrigem;
                    envio.CepDestino = destinoResult.Cep?.Cep ?? entrada.CepDestino;
                    envio.Endereco = entrada.Endereco ?? string.Empty;
                string? email = User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User?.FindFirst(ClaimTypes.Name)?.Value
                    ?? User?.FindFirst("email")?.Value
                    ?? User?.FindFirst("unique_name")?.Value
                    ?? User?.Identity?.Name;
                if (string.IsNullOrWhiteSpace(email))
                {
                    return Unauthorized(new { messagem = "Usuário não identificado no token." });
                }

                var usuario = await _usuarioRepository.FindByEmailAsync(email, ct);
                if (usuario == null)
                {
                    return Unauthorized(new { messagem = "Usuário não encontrado." });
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

                var result = await _calculoEnvioService.CalculateAsync(req, ct);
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

                var frete = new Frete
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

                var response = _mapper.Map<EnvioResponseDTO>(envio);

                return Ok(new
                {

                    NomeRemetente = response.NomeRemetente,
                    CepOrigem = response.CepOrigem,
                    CepDestino = response.CepDestino,
                    Frete = response.Frete,
                    mensagem = "Cálculo de frete realizado com sucesso",
                });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Erro ao processar envio");
                return Problem(detail: "Erro ao processar o envio.", title: "Erro interno ao processar envio", statusCode: 500);
            }
        }

        [HttpGet("envios")]
        public async Task<IActionResult> PegarTodosEnvios()
        {
            var envios = await _envioRepository.PegarTodosAsync();
            var mapped = _mapper.Map<IEnumerable<EnvioResponseDTO>>(envios);
            return Ok(new { Mensagem = "Envios recuperados com sucesso", Envios = mapped });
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
                return NotFound(new { messagem = "Envio não encontrado." });

            string? email = User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst(ClaimTypes.Name)?.Value
                ?? User?.FindFirst("email")?.Value
                ?? User?.FindFirst("unique_name")?.Value
                ?? User?.Identity?.Name;

            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { messagem = "Usuário não identificado no token." });

            var usuario = await _usuarioRepository.FindByEmailAsync(email, ct);
            if (usuario == null)
                return Unauthorized(new { messagem = "Usuário não encontrado." });

            if (envio.UsuarioId != usuario.Id)
                return Forbid();

            var response = _mapper.Map<EnvioResponseDTO>(envio);
            return Ok(response);
        }
    }
}
