using EnvioRapido.Domain.Models;
using EnvioRapido.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EnvioRapido.Infrastructure.Repositories
{
    public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
    {
        private readonly EnvioRapidoDbContext _db;

        public UsuarioRepository(EnvioRapidoDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<Usuario?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _db.Usuarios.AnyAsync(u => u.Email == email, cancellationToken);
        }
    }
}
