using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Application.Interfaces;

namespace EnvioRapido.API.Controllers
{
 
    [ApiController]
    [Route("shipment")]
    public class ShipmentController : ControllerBase
    {
        private readonly IShipmentCalculatorService _shipmentService;
        public ShipmentController(IShipmentCalculatorService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] EnviosDTO entrada, CancellationToken ct)
        {
            if (entrada is null)
                return BadRequest("Requisição inválida.");

            // Mapear para payload do Melhor Envio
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
    }
}
