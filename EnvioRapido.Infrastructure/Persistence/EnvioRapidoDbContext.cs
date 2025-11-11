
using EnvioRapido.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace EnvioRapido.Infrastructure.Persistence
{
    public class EnvioRapidoDbContext : DbContext
    {
        public EnvioRapidoDbContext(DbContextOptions<EnvioRapidoDbContext> options) : base(options)
        {
        }
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Frete> Fretes { get; set; } = null!;
        public DbSet<Envio> Envios { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.Property(e => e.SenhaHash)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<Frete>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ValorPAC)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.PrazoPAC)
                .IsRequired();

            entity.Property(e => e.ValorSEDEX)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.PrazoSEDEX)
                .IsRequired();
        });

        modelBuilder.Entity<Envio>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.NomeRemetente)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Endereco)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.CepOrigem)
                .IsRequired()
                .HasMaxLength(9);

            entity.Property(e => e.CepDestino)
                .IsRequired()
                .HasMaxLength(9);

            
            entity.Property(e => e.LarguraCaixa)
                .IsRequired()
                .HasColumnType("decimal(8,2)");

            entity.Property(e => e.AlturaCaixa)
                .IsRequired()
                .HasColumnType("decimal(8,2)");

            entity.Property(e => e.ComprimentoCaixa)
                .IsRequired()
                .HasColumnType("decimal(8,2)");

            entity.Property(e => e.DataEnvio)
                .IsRequired();

        
            entity.HasIndex(e => e.UsuarioId);
            entity.HasIndex(e => e.CepDestino);

         
            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Envios)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Frete)
                .WithMany()
                .HasForeignKey(e => e.FreteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        }
    }
}