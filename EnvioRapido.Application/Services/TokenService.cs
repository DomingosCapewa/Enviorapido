using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EnvioRapido.Application.Services
{
    
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreateToken(Usuario usuario)
        {
            var key = _configuration["Jwt:Key"] ?? string.Empty;
            var issuer = _configuration["Jwt:Issuer"] ?? "EnvioRapido";
            var audience = _configuration["Jwt:Audience"] ?? "EnvioRapido";
            var expirationHours = int.TryParse(_configuration["Jwt:ExpirationHours"], out var eh) ? eh : 1;

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(expirationHours),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
