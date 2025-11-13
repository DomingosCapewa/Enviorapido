using EnvioRapido.Domain.Models;

namespace EnvioRapido.Infrastructure.Repositories
{
    public interface IEnvioRepository : IRepository<Envio>
    {
        Task<IEnumerable<Envio>> PegarTodosAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<Envio>> PegarUsuarioPorIdAsync(int usuarioId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Envio>> PegarPorCepDestinoAsync(string cepDestino, CancellationToken cancellationToken = default);
    }
}
