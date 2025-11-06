using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Domain.Models;
using EnvioRapido.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using EnvioRapido.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;

namespace EnvioRapido.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly EnvioRapidoDbContext _db;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public AuthController(EnvioRapidoDbContext db, ITokenService tokenService, IPasswordHasher<Usuario> passwordHasher)
        {
            _db = db;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
        }


        [HttpPost("login")]
        public IActionResult Login([FromBody] UsuarioLoginDTO credenciais)
        {
            try
            {
                var usuario = _db.Usuarios.FirstOrDefault(u => u.Email == credenciais.Email);
                if (usuario == null)
                    return Unauthorized(new { Mensagem = "Credenciais inválidas" });

              
                var verifyResult = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash ?? string.Empty, credenciais.Senha);

                
                if (verifyResult == PasswordVerificationResult.Failed && usuario.SenhaHash == credenciais.Senha)
                {
                   
                    usuario.SenhaHash = _passwordHasher.HashPassword(usuario, credenciais.Senha);
                    _db.SaveChanges();
                }
                else if (verifyResult == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new { Mensagem = "Credenciais inválidas" });
                }

                var token = _tokenService.CreateToken(usuario);
                return Ok(new { mensagem = "Login realizado com sucesso!", token });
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
              
                if (_db.Usuarios.Any(u => u.Email == registerDto.Email))
                {
                    return BadRequest(new { Message = "Já existe um usuário com esse e-mail." });
                }

                var usuario = new Usuario
                {
                    Nome = registerDto.Nome,
                    Email = registerDto.Email
                };

              
                usuario.SenhaHash = _passwordHasher.HashPassword(usuario, registerDto.Senha);

                _db.Usuarios.Add(usuario);
                _db.SaveChanges();

                return Ok(new { Message = "Usuário registrado com sucesso.", User = new { usuario.Id, usuario.Nome, usuario.Email, usuario.DataCadastro } });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Erro ao registrar usuário.", Details = ex.Message });
            }
        }
    }

   
}
       


