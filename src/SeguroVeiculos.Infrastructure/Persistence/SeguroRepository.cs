using Microsoft.EntityFrameworkCore;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Domain.Entities;

namespace SeguroVeiculos.Infrastructure.Persistence;

public sealed class SeguroRepository : ISeguroRepository
{
    private readonly SeguroDbContext _context;

    public SeguroRepository(SeguroDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Seguro seguro, CancellationToken cancellationToken)
    {
        await _context.Seguros.AddAsync(seguro, cancellationToken);
    }

    public async Task<Seguro?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Seguros
            .AsNoTracking()
            .Include(seguro => seguro.Veiculo)
            .Include(seguro => seguro.Segurado)
            .FirstOrDefaultAsync(seguro => seguro.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Seguro>> ListarAsync(CancellationToken cancellationToken)
    {
        return await _context.Seguros
            .AsNoTracking()
            .Include(seguro => seguro.Veiculo)
            .Include(seguro => seguro.Segurado)
            .OrderBy(seguro => seguro.CriadoEmUtc)
            .ToListAsync(cancellationToken);
    }

    public Task SalvarAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
