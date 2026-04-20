using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Application.Reports.Response;
using SeguroVeiculos.Application.Seguros.Mapper;
using SeguroVeiculos.Application.Seguros.Requests;
using SeguroVeiculos.Application.Seguros.Responses;
using SeguroVeiculos.Domain.Entities;
using SeguroVeiculos.Domain.Services;

namespace SeguroVeiculos.Application.Seguros.Services;

public sealed class SeguroService
{
    private readonly ISeguroRepository _repository;
    private readonly CalculadoraSeguro _calculadoraSeguro;

    public SeguroService(ISeguroRepository repository, CalculadoraSeguro calculadoraSeguro)
    {
        _repository = repository;
        _calculadoraSeguro = calculadoraSeguro;
    }

    public async Task<SeguroResponse> CriarAsync(CriarSeguroRequest request, CancellationToken cancellationToken)
    {
        var veiculo = new Veiculo(request.ValorVeiculo, request.MarcaModeloVeiculo);
        var segurado = new Segurado(request.NomeSegurado, request.CpfSegurado, request.IdadeSegurado);
        var calculo = _calculadoraSeguro.Calcular(veiculo.Valor);
        var seguro = new Seguro(veiculo, segurado, calculo);

        await _repository.AdicionarAsync(seguro, cancellationToken);
        await _repository.SalvarAsync(cancellationToken);

        return seguro.ToResponse();
    }

    public async Task<SeguroResponse?> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        var seguro = await _repository.ObterPorIdAsync(id, cancellationToken);
        return seguro?.ToResponse();
    }

    public async Task<RelatorioMediasSegurosResponse> GerarRelatorioMediasAsync(CancellationToken cancellationToken)
    {
        var seguros = await _repository.ListarAsync(cancellationToken);

        if (seguros.Count == 0)
        {
            return new RelatorioMediasSegurosResponse(0, 0, 0, 0, 0, 0);
        }

        return new RelatorioMediasSegurosResponse(
            seguros.Count,
            Arredondar(seguros.Average(seguro => seguro.Veiculo.Valor)),
            ArredondarTaxa(seguros.Average(seguro => seguro.TaxaRisco)),
            Arredondar(seguros.Average(seguro => seguro.PremioRisco)),
            Arredondar(seguros.Average(seguro => seguro.PremioPuro)),
            Arredondar(seguros.Average(seguro => seguro.PremioComercial)));
    }

    private static decimal ArredondarTaxa(decimal valor)
    {
        return Math.Round(valor, 4, MidpointRounding.AwayFromZero);
    }

    private static decimal Arredondar(decimal valor)
    {
        return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
    }
}
