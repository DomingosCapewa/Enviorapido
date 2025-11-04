
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EnvioRapido.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnvioController : ControllerBase
    {
        [HttpPost("enviar")]
        public IActionResult Enviar()
        {
            return Ok(new { Message = "Pedido enviado com sucesso." });
        }
    }
}