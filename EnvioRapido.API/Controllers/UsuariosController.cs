using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using EnvioRapido.Application.DTOs;
using EnvioRapido.Application.Interfaces;

using EnvioRapido.Domain.Models;

using EnvioRapido.Infrastructure.Repositories;



namespace EnvioRapido.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
    private readonly IUsuarioRepository _usuarioRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly ILogger<UsuariosController> _logger;

        private readonly IEnviarEmailService _enviarEmailService;
        public UsuariosController(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork, ITokenService tokenService, IPasswordHasher<Usuario> passwordHasher, IEnviarEmailService enviarEmailService, ILogger<UsuariosController> logger)
        {
            _usuarioRepository = usuarioRepository;
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
            _enviarEmailService = enviarEmailService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDTO credenciais)
        {
            try
            {
                var usuario = await _usuarioRepository.FindByEmailAsync(credenciais.Email);
                if (usuario == null)
                    return Unauthorized(new { Mensagem = "Credenciais inválidas" });

                var verifyResult = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash ?? string.Empty, credenciais.Senha);

                if (verifyResult == PasswordVerificationResult.Failed && usuario.SenhaHash == credenciais.Senha)
                {
                    usuario.SenhaHash = _passwordHasher.HashPassword(usuario, credenciais.Senha);
                    await _unitOfWork.SaveChangesAsync();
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
        public async Task<IActionResult> Register([FromBody] UsuarioCreateDTO registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                if (await _usuarioRepository.EmailExistsAsync(registerDto.Email ?? string.Empty))
                {
                    return BadRequest(new { Message = "Já existe um usuário com esse e-mail." });
                }

                var usuario = new Usuario
                {
                    Nome = registerDto.Nome ?? string.Empty,
                    Email = registerDto.Email ?? string.Empty,
                    // CEP removed from registration flow; model has default empty string.

                };

                usuario.SenhaHash = _passwordHasher.HashPassword(usuario, registerDto.Senha ?? string.Empty);

                await _usuarioRepository.AddAsync(usuario);
                try
                {
                    await _unitOfWork.SaveChangesAsync();
                }
                catch (DbUpdateException dbEx)
                {
                    _logger.LogError(dbEx, "DB error ao salvar usuário {Email}", registerDto.Email);
                    var inner = dbEx.InnerException?.Message ?? dbEx.Message;
                    return BadRequest(new { Message = "Erro ao salvar usuário no banco de dados.", Details = inner });
                }
                _logger.LogInformation("Tentando enviar e-mail para {Email}", registerDto.Email);

                _ = Task.Run(async () =>
                {
                    try
                    {
                        string htmlBody = $@"
                                <!DOCTYPE html>
                                <html lang='pt-BR'>
                                <head>
                                <meta charset='UTF-8'>
                                <title>Bem-vindo ao Envio Rápido!</title>
                                </head>
                                <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 0;'>
                                <table align='center' cellpadding='0' cellspacing='0' width='600' 
                                        style='background-color: #ffffff; margin-top: 40px; border-radius: 8px; box-shadow: 0 0 10px rgba(0,0,0,0.1);'>
                                    <tr>
                                    <td align='center' bgcolor='#4CAF50' style='padding: 30px 0; color: #ffffff; border-radius: 8px 8px 0 0;'>
                                        <h1> Bem-vindo ao Envio Rápido!</h1>
                                    </td>
                                    </tr>
                                    <tr>
                                    <td style='padding: 30px; color: #333333;'>
                                        <p>Olá <strong>{registerDto.Nome}</strong>,</p>
                                        <p>Estamos muito felizes em ter você conosco!</p>
                                        <p>Agora você faz parte da nossa comunidade e poderá aproveitar todos os recursos da plataforma 
                                        <strong>Envio Rápido</strong> para facilitar o envio de mensagens e notificações.</p>

                                        <p>Se precisar de ajuda, entre em contato com nosso suporte. Estamos aqui para te ajudar!</p>

                                        <p style='margin-top: 40px;'>Atenciosamente,<br>
                                        <strong>Equipe Envio Rápido</strong></p>
                                    </td>
                                    </tr>
                                </table>
                                </body>
                                </html>";
                        await _enviarEmailService.EnviarEmailAsync(
                            registerDto.Email ?? string.Empty,
                            "Bem-vindo ao Envio Rápido!",
                            htmlBody
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Falha ao enviar e-mail para {Email}", registerDto.Email);
                    }
                });

                return Ok(new { Message = "Usuário registrado com sucesso." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao registrar usuário {Email}", registerDto.Email);
                return BadRequest(new { Message = "Erro ao registrar usuário.", Details = ex.Message });
            }
        }
        // [HttpPost("reset-password")]
        // public IActionResult ResetPassword()
        // {
        //     try
        //     {
               
        //         return Ok("Instruções para redefinir a senha foram enviadas para o seu e-mail.");
        //     }
        //     catch (Exception ex)
        //     {
        //         return BadRequest(new { Message = "Erro ao processar a solicitação de redefinição de senha.", Details = ex.Message });
        //     }
        // }

        // [HttpPost("change-password")]
        // public IActionResult ChangePassword()
        // {
        //     return Ok("Endpoint de alteração de senha - Em construção");
        // }

        // [HttpDelete("delete-account")] //vou adicionar um admin para poder controlar as contas dos usuários e ao invez de remover ele irá desativar a conta impossibilitando o manuseio do sistema 
        // public IActionResult DeleteAccount()
        // {
        //     return Ok("Endpoint de exclusão de conta - Em construção");
        // }
    }
}
        


