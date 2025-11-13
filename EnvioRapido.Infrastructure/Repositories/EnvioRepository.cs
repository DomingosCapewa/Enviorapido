using EnvioRapido.Domain.Models;
using EnvioRapido.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace EnvioRapido.Infrastructure.Repositories
{
    public class EnvioRepository : GenericRepository<Envio>, IEnvioRepository
    {
        private readonly EnvioRapidoDbContext _db;

        public EnvioRepository(EnvioRapidoDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Envio>> FindByUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default)
        {
            return await _db.Envios
                .AsNoTracking()
                .Where(e => e.UsuarioId == usuarioId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Envio>> FindByCepDestinoAsync(string cepDestino, CancellationToken cancellationToken = default)
        {
            return await _db.Envios
                .AsNoTracking()
                .Where(e => e.CepDestino == cepDestino)
                .ToListAsync(cancellationToken);
        }
    }
}
