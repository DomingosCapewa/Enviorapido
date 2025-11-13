using Microsoft.EntityFrameworkCore;

using EnvioRapido.Domain.Models;
using EnvioRapido.Infrastructure.Persistence;

namespace EnvioRapido.Infrastructure.Repositories
{
    public class EnvioRepository : GenericRepository<Envio>, IEnvioRepository
    {
        private readonly EnvioRapidoDbContext _db;

        public EnvioRepository(EnvioRapidoDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Envio>> PegarTodosAsync(CancellationToken cancellationToken = default)
        {
            var envios = await _db.Envios
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            return envios;
        }

        public async Task<IEnumerable<Envio>> PegarUsuarioPorIdAsync(int usuarioId, CancellationToken cancellationToken = default)
        {
            return await _db.Envios
                .AsNoTracking()
                .Where(e => e.UsuarioId == usuarioId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Envio>> PegarPorCepDestinoAsync(string cepDestino, CancellationToken cancellationToken = default)
        {
            return await _db.Envios
                .AsNoTracking()
                .Where(e => e.CepDestino == cepDestino)
                .ToListAsync(cancellationToken);
        }
    }
}
