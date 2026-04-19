using SeguroVeiculos.Domain.Entities;

namespace SeguroVeiculos.Application.Abstractions;

public interface ISeguroRepository
{
    Task AdicionarAsync(Seguro seguro, CancellationToken cancellationToken);
    Task<Seguro?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Seguro>> ListarAsync(CancellationToken cancellationToken);
    Task SalvarAsync(CancellationToken cancellationToken);
}
