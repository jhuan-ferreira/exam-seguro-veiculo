namespace SeguroVeiculos.Application.Reports;

public sealed record RelatorioMediasSegurosResponse(
    int QuantidadeSeguros,
    decimal MediaValorVeiculo,
    decimal MediaTaxaRisco,
    decimal MediaPremioRisco,
    decimal MediaPremioPuro,
    decimal MediaPremioComercial);
