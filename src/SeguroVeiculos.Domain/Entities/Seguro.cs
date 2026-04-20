using SeguroVeiculos.Domain.ValueObjects;

namespace SeguroVeiculos.Domain.Entities;

public sealed class Seguro
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid VeiculoId { get; private set; }
    public Veiculo Veiculo { get; private set; } = null!;
    public Guid SeguradoId { get; private set; }
    public Segurado Segurado { get; private set; } = null!;
    public decimal TaxaRisco { get; private set; }
    public decimal PremioRisco { get; private set; }
    public decimal PremioPuro { get; private set; }
    public decimal PremioComercial { get; private set; }
    public DateTime CriadoEmUtc { get; private set; } = DateTime.UtcNow;

    private Seguro()
    {
    }

    public Seguro(Veiculo veiculo, Segurado segurado, CalculoSeguro calculo)
    {
        Veiculo = veiculo;
        VeiculoId = veiculo.Id;
        Segurado = segurado;
        SeguradoId = segurado.Id;
        TaxaRisco = calculo.TaxaRisco;
        PremioRisco = calculo.PremioRisco;
        PremioPuro = calculo.PremioPuro;
        PremioComercial = calculo.PremioComercial;
    }

    public static Seguro Rehydrate(
        Guid id,
        Veiculo veiculo,
        Segurado segurado,
        decimal taxaRisco,
        decimal premioRisco,
        decimal premioPuro,
        decimal premioComercial,
        DateTime criadoEmUtc)
    {
        return new Seguro
        {
            Id = id,
            Veiculo = veiculo,
            VeiculoId = veiculo.Id,
            Segurado = segurado,
            SeguradoId = segurado.Id,
            TaxaRisco = taxaRisco,
            PremioRisco = premioRisco,
            PremioPuro = premioPuro,
            PremioComercial = premioComercial,
            CriadoEmUtc = criadoEmUtc
        };
    }
}
