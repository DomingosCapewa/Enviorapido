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
        public async Task<IActionResult> Calculate([FromBody] ShipmentCalculateRequestDTO request, CancellationToken ct)
        {
            if (request is null)
                return BadRequest("Requisição inválida.");

            var json = await _shipmentService.CalculateAsync(request, ct);
            return Content(json, "application/json");
        }
    }
}
