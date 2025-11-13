using EnvioRapido.Domain.Models;

namespace EnvioRapido.Infrastructure.Repositories
{
    public interface IEnvioRepository : IRepository<Envio>
    {
        Task<IEnumerable<Envio>> FindByUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Envio>> FindByCepDestinoAsync(string cepDestino, CancellationToken cancellationToken = default);
    }
}
