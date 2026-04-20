namespace SeguroVeiculos.Application.Seguros.Requests;

public sealed record CriarSeguroRequest(
    decimal ValorVeiculo,
    string MarcaModeloVeiculo,
    string NomeSegurado,
    string CpfSegurado,
    int IdadeSegurado);
