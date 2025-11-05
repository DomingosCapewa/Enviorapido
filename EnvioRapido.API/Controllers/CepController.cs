using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Health_Track.Interfaces;
using Health_Track.Models;

namespace Health_Track.Controllers
{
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