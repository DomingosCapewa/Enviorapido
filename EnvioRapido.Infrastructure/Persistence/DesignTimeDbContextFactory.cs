using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EnvioRapido.Infrastructure.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EnvioRapidoDbContext>
    {
        public EnvioRapidoDbContext CreateDbContext(string[] args)
        {
        
            var solutionRoot = Directory.GetCurrentDirectory();
            var apiPath = Path.Combine(solutionRoot, "..", "EnvioRapido.API");
            var basePath = Directory.Exists(apiPath) ? apiPath : solutionRoot;

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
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
