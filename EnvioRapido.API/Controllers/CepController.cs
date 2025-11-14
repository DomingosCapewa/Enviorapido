using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using EnvioRapido.Application.Interfaces;
using AutoMapper;

using EnvioRapido.Domain.Models;
using EnvioRapido.Application.DTOs;

namespace EnvioRapido.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("cep")]
    public class CepController : ControllerBase
    {
        private readonly IcepApiService _cepService;
        private readonly IMapper _mapper;

        public CepController(IcepApiService cepService, IMapper mapper)
        {
            _cepService = cepService;
            _mapper = mapper;
        }

        [HttpGet("{cep}")]
        public async Task<ActionResult<CepResponseDTO>> Get(string cep)
        {
            var result = await _cepService.GetAddressByCepAsync(cep);
            if (result == null)
                return StatusCode(500, new ErrorResponse { Message = "Resultado inesperado do serviço de CEP" });

            if (result.IsInvalid)
                return BadRequest(new ErrorResponse { Message = result.Message ?? "CEP inválido" });

            if (result.IsNotFound)
                return NotFound(new ErrorResponse { Message = result.Message ?? "CEP não encontrado" });

            if (result.Success && result.Cep != null)
            {
                if (IsEmptyCep(result.Cep))
                    return NotFound(new ErrorResponse { Message = result.Message ?? "CEP não encontrado" });

                var mapped = _mapper.Map<CepResponseDTO>(result.Cep);
                return Ok(mapped);
            }

            return StatusCode(502, new ErrorResponse { Message = result.Message ?? "Erro ao consultar serviço de CEP" });
        }

        private static bool IsEmptyCep(CepResponse cep)
        {
            if (cep == null) return true;
            return string.IsNullOrWhiteSpace(cep.Cep)
                && string.IsNullOrWhiteSpace(cep.Logradouro)
                && string.IsNullOrWhiteSpace(cep.Complemento)
                && string.IsNullOrWhiteSpace(cep.Bairro)
                && string.IsNullOrWhiteSpace(cep.Localidade)
                && string.IsNullOrWhiteSpace(cep.Uf)
                && string.IsNullOrWhiteSpace(cep.Ibge)
                && string.IsNullOrWhiteSpace(cep.Gia);
        }
    }
}