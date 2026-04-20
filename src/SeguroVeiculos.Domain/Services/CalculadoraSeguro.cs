using SeguroVeiculos.Domain.ValueObjects;

namespace SeguroVeiculos.Domain.Services;

public sealed class CalculadoraSeguro
{
    public const decimal MargemSeguranca = 0.03m;
    public const decimal Lucro = 0.05m;

    public CalculoSeguro Calcular(decimal valorVeiculo)
    {
        if (valorVeiculo <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(valorVeiculo), "O valor do veiculo deve ser maior que zero.");
        }

        var taxaRisco = (valorVeiculo * 5m) / (2m * valorVeiculo) / 100m;
        var premioRisco = taxaRisco * valorVeiculo;
        var premioPuro = premioRisco * (1m + MargemSeguranca);
        var premioComercial = premioPuro * (1m + Lucro);

        return new CalculoSeguro(
            ArredondarTaxa(taxaRisco),
            Arredondar(premioRisco),
            Arredondar(premioPuro),
            Arredondar(premioComercial));
    }

    private static decimal ArredondarTaxa(decimal valor)
    {
        return Math.Round(valor, 4, MidpointRounding.AwayFromZero);
    }

    private static decimal Arredondar(decimal valor)
    {
        return Math.Truncate(valor * 100m) / 100m;
    }
}
