namespace SeguroVeiculos.Application.Seguros;

public sealed record CriarSeguroRequest(
    decimal ValorVeiculo,
    string MarcaModeloVeiculo,
    string NomeSegurado,
    string CpfSegurado,
    int IdadeSegurado);
