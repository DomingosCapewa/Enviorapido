
using EnvioRapido.Domain.Models;
using EnvioRapido.Application.Services;

namespace EnvioRapido.Application.Interfaces
{
    public interface IcepApiService
    {
        Task<ConsultaCepResult> GetAddressByCepAsync(string cep);
    }
}