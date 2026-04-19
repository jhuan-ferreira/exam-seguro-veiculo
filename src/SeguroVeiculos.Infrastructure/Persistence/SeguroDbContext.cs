using Microsoft.EntityFrameworkCore;
using SeguroVeiculos.Domain.Entities;

namespace SeguroVeiculos.Infrastructure.Persistence;

public sealed class SeguroDbContext : DbContext
{
    public SeguroDbContext(DbContextOptions<SeguroDbContext> options)
        : base(options)
    {
    }

    public DbSet<Seguro> Seguros => Set<Seguro>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Segurado> Segurados => Set<Segurado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Veiculo>(builder =>
        {
            builder.ToTable("Veiculos");
            builder.HasKey(veiculo => veiculo.Id);
            builder.Property(veiculo => veiculo.Valor).HasPrecision(18, 2).IsRequired();
            builder.Property(veiculo => veiculo.MarcaModelo).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<Segurado>(builder =>
        {
            builder.ToTable("Segurados");
            builder.HasKey(segurado => segurado.Id);
            builder.Property(segurado => segurado.Nome).HasMaxLength(120).IsRequired();
            builder.Property(segurado => segurado.Cpf).HasMaxLength(14).IsRequired();
            builder.Property(segurado => segurado.Idade).IsRequired();
        });

        modelBuilder.Entity<Seguro>(builder =>
        {
            builder.ToTable("Seguros");
            builder.HasKey(seguro => seguro.Id);
            builder.Property(seguro => seguro.TaxaRisco).HasPrecision(18, 2).IsRequired();
            builder.Property(seguro => seguro.PremioRisco).HasPrecision(18, 2).IsRequired();
            builder.Property(seguro => seguro.PremioPuro).HasPrecision(18, 2).IsRequired();
            builder.Property(seguro => seguro.PremioComercial).HasPrecision(18, 2).IsRequired();
            builder.Property(seguro => seguro.CriadoEmUtc).IsRequired();

            builder.HasOne(seguro => seguro.Veiculo)
                .WithMany()
                .HasForeignKey(seguro => seguro.VeiculoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(seguro => seguro.Segurado)
                .WithMany()
                .HasForeignKey(seguro => seguro.SeguradoId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
