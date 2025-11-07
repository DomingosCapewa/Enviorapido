using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(Usuario usuario);
    }
}
