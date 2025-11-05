
using System.Threading.Tasks;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Interfaces
{
    public interface IcepApiService
    {
        Task<CepResponse> GetAddressByCepAsync(string cep);
    }
}