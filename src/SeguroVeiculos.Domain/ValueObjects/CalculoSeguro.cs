namespace SeguroVeiculos.Domain.ValueObjects;

public sealed record CalculoSeguro(
    decimal TaxaRisco,
    decimal PremioRisco,
    decimal PremioPuro,
    decimal PremioComercial);
