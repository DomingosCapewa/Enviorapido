using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using EnvioRapido.Application.DTOs;
using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EnvioController : ControllerBase
    {
        private readonly IcepApiService _cepService;
        private readonly ICotacaoApiService _cotacaoService;
        private readonly ILogger<EnvioController> _logger;

        public EnvioController(IcepApiService cepService, ICotacaoApiService cotacaoService, ILogger<EnvioController> logger)
        {
            _cepService = cepService;
            _cotacaoService = cotacaoService;
            _logger = logger;
        }

        [HttpPost("cotar")]
        public async Task<ActionResult<List<CotacaoResponse>>> Cotar([FromBody] CotacaoRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var origem = await _cepService.GetAddressByCepAsync(request.CepOrigem);
            if (origem == null)
                return BadRequest(new { mensagem = $"CEP de origem inválido: {request.CepOrigem}" });

            var destino = await _cepService.GetAddressByCepAsync(request.CepDestino);
            if (destino == null)
                return BadRequest(new { mensagem = $"CEP de destino inválido: {request.CepDestino}" });

            var enviosDto = new EnviosDTO
            {
                NomeRemitente = request.NomeRemetente ?? string.Empty,
                Endereco = request.Endereco ?? string.Empty,
                CepOrigem = request.CepOrigem,
                CepDestino = request.CepDestino,
                LarguraCaixa = request.LarguraCaixa,
                AlturaCaixa = request.AlturaCaixa,
                ComprimentoCaixa = request.ComprimentoCaixa,
                Peso = request.Peso
            };

            try
            {
                var cotacoes = await _cotacaoService.GetCotacaoAsync(origem, enviosDto);
                if (cotacoes == null || cotacoes.Count == 0)
                {
                    return StatusCode(502, new { message = "Não foi possível obter cotações do provedor externo." });
                }

                return Ok(cotacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter cotações externas");
                return StatusCode(502, new { message = "Erro ao consultar serviço de cotação externa." });
            }
        }
    }
}