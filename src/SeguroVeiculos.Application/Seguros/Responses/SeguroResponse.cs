namespace SeguroVeiculos.Application.Seguros.Responses;

public sealed record SeguroResponse(
    Guid Id,
    VeiculoResponse Veiculo,
    SeguradoResponse Segurado,
    decimal TaxaRisco,
    decimal PremioRisco,
    decimal PremioPuro,
    decimal PremioComercial,
    DateTime CriadoEmUtc);

public sealed record VeiculoResponse(decimal Valor, string MarcaModelo);

public sealed record SeguradoResponse(string Nome, string Cpf, int Idade);
