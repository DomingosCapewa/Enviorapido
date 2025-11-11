using System.Threading.Tasks;
using EnvioRapido.Application.DTOs;

namespace EnvioRapido.Application.Interfaces
{
    public interface IShipmentCalculatorService
    {
        Task<ShipmentCalculateResponseDTO> CalculateAsync(ShipmentCalculateRequestDTO request, CancellationToken ct = default);
    }
}
