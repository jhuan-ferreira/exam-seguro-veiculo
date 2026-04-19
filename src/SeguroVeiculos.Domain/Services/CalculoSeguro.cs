namespace SeguroVeiculos.Domain.Services;

public sealed record CalculoSeguro(
    decimal TaxaRisco,
    decimal PremioRisco,
    decimal PremioPuro,
    decimal PremioComercial);
