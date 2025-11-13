using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EnvioRapido.Infrastructure.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EnvioRapidoDbContext>
    {
        public EnvioRapidoDbContext CreateDbContext(string[] args)
        {
        
            var caminhoSolucao = Directory.GetCurrentDirectory();
            var caminhoApi = Path.Combine(caminhoSolucao, "..", "EnvioRapido.API");
            var caminhoBase = Directory.Exists(caminhoApi) ? caminhoApi : caminhoSolucao;

            var configuracao = new ConfigurationBuilder()
                .SetBasePath(caminhoBase)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuracao.GetConnectionString("DefaultConnection")
                                   ?? Environment.GetEnvironmentVariable("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Set it in EnvioRapido.API/appsettings.json or as environment variable 'DefaultConnection'.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<EnvioRapidoDbContext>();
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            return new EnvioRapidoDbContext(optionsBuilder.Options);
        }
    }
}
