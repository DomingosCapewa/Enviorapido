using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Domain.Models;
using EnvioRapido.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace EnvioRapido.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly EnvioRapidoDbContext _db;
        
        public AuthController(EnvioRapidoDbContext db)
        {
            _db = db;
        }


        [HttpPost("login")]
        public IActionResult Login([FromBody] UsuarioLoginDTO credenciais)
        {
            try
            {
                var usuario = _db.Usuarios.FirstOrDefault(u => u.Email == credenciais.Email);
                if (usuario != null && usuario.SenhaHash == credenciais.Senha)
                {
                    return Ok(new { mensagem = "Login realizado com sucesso!", respose = usuario });
                }
                else
                {
                    return Unauthorized(new { Mensagem = "Credenciais inválidas" });
                }

            } 
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Erro ao logar usuário.", Details = ex.Message });
            }

        }
        
        [HttpPost("register")]
        public IActionResult Register([FromBody] UsuarioCreateDTO registerDto)
        {
            try
            {
                var usuario = new Usuario
                {
                    Nome = registerDto.Nome,
                    Email = registerDto.Email,
                    SenhaHash = registerDto.Senha
                };
                _db.Usuarios.Add(usuario);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Erro ao registrar usuário.", Details = ex.Message });
            }

            return Ok(new { Message = "Usuário registrado com sucesso." });
        }
    }

   
}
       


