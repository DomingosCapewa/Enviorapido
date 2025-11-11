using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Application.Interfaces;
using EnvioRapido.Infrastructure.Persistence;

namespace EnvioRapido.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api")]
    public class EnviosController : ControllerBase

    {
        private readonly EnvioRapidoDbContext _db;
        private readonly IShipmentCalculatorService _shipmentService;
        public EnviosController(EnvioRapidoDbContext db, IShipmentCalculatorService shipmentService)
        {
            _db = db;
            _shipmentService = shipmentService;
        }

        [HttpPost("envios")]
        public async Task<IActionResult> Calculate([FromBody] EnviosDTO entrada, CancellationToken ct)
        {
            if (entrada is null)
                return BadRequest("Requisição inválida.");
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
            return Ok(result);
        }

        [HttpGet("pedidos/{pedidoId}/status")]
        public IActionResult GetShipmentStatus(int pedidoId)
        {
        
            return Ok("Em desenvolvimento");
        }
    }
}
