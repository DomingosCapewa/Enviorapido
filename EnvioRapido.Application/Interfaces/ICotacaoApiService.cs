using EnvioRapido.Application.DTOs;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Interfaces
{
    public interface ICotacaoApiService
    {
        Task<List<CotacaoResponse>> GetCotacaoAsync(CepResponse resposta, EnviosDTO dados);
    }
}