using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace EnvioRapido.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login()
        {
            return Ok(new { Token = "token123" });

        }
        
        [HttpPost("register")]
        public IActionResult Register()
        {
            return Ok(new { Message = "Usuário registrado com sucesso." });
        }
    }
}