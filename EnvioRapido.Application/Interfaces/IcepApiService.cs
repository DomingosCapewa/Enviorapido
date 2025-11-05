using Health_Track.Models;
using System.Threading.Tasks;

namespace Health_Track.Interfaces
{
    public interface IcepApiService
    {
        Task<CepResponse> GetAddressByCepAsync(string cep);
    }
}