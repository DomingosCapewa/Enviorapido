using System.Threading.Tasks;
using EnvioRapido.Application.DTOs;

namespace EnvioRapido.Application.Interfaces
{
    public interface ICalculoEnvioService
    {
        Task<CalculoEnvioResponseDTO> CalculateAsync(ShipmentCalculateRequestDTO request, CancellationToken ct = default);
    }
}
