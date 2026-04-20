using SeguroVeiculos.Application.Seguros.Responses;
using SeguroVeiculos.Domain.Entities;

namespace SeguroVeiculos.Application.Seguros.Mapper;

public static class SeguroMapper
{
    public static SeguroResponse ToResponse(this Seguro seguro)
    {
        return new SeguroResponse(
            seguro.Id,
            new VeiculoResponse(seguro.Veiculo.Valor, seguro.Veiculo.MarcaModelo),
            new SeguradoResponse(seguro.Segurado.Nome, seguro.Segurado.Cpf, seguro.Segurado.Idade),
            seguro.TaxaRisco,
            seguro.PremioRisco,
            seguro.PremioPuro,
            seguro.PremioComercial,
            seguro.CriadoEmUtc);
    }
}
