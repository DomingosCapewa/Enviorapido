using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("cep")]
    public class CepController : ControllerBase
    {
        private readonly IcepApiService _cepService;
        public CepController(IcepApiService cepService) => _cepService = cepService;

        [HttpGet("{cep}")]
        public async Task<ActionResult<CepResponse>> Get(string cep)
        {
            var result = await _cepService.GetAddressByCepAsync(cep);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}