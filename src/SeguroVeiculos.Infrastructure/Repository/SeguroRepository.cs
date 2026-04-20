using Dapper;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Domain.Entities;
using SeguroVeiculos.Infrastructure.Persistence;

namespace SeguroVeiculos.Infrastructure.Repository;

public sealed class SeguroRepository : ISeguroRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;
    private readonly List<Seguro> _segurosPendentes = [];

    public SeguroRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public Task AdicionarAsync(Seguro seguro, CancellationToken cancellationToken)
    {
        _segurosPendentes.Add(seguro);
        return Task.CompletedTask;
    }

    public async Task<Seguro?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                s.Id,
                s.VeiculoId,
                s.SeguradoId,
                s.TaxaRisco,
                s.PremioRisco,
                s.PremioPuro,
                s.PremioComercial,
                s.CriadoEmUtc,
                v.Valor AS VeiculoValor,
                v.MarcaModelo AS VeiculoMarcaModelo,
                sg.Nome AS SeguradoNome,
                sg.Cpf AS SeguradoCpf,
                sg.Idade AS SeguradoIdade
            FROM Seguros s
            INNER JOIN Veiculos v ON v.Id = s.VeiculoId
            INNER JOIN Segurados sg ON sg.Id = s.SeguradoId
            WHERE s.Id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        var row = await connection.QuerySingleOrDefaultAsync<SeguroRow>(
            new CommandDefinition(sql, new { Id = id.ToString() }, cancellationToken: cancellationToken));

        return row is null ? null : Mapear(row);
    }

    public async Task<IReadOnlyList<Seguro>> ListarAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                s.Id,
                s.VeiculoId,
                s.SeguradoId,
                s.TaxaRisco,
                s.PremioRisco,
                s.PremioPuro,
                s.PremioComercial,
                s.CriadoEmUtc,
                v.Valor AS VeiculoValor,
                v.MarcaModelo AS VeiculoMarcaModelo,
                sg.Nome AS SeguradoNome,
                sg.Cpf AS SeguradoCpf,
                sg.Idade AS SeguradoIdade
            FROM Seguros s
            INNER JOIN Veiculos v ON v.Id = s.VeiculoId
            INNER JOIN Segurados sg ON sg.Id = s.SeguradoId
            ORDER BY s.CriadoEmUtc;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<SeguroRow>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return rows.Select(Mapear).ToList();
    }

    public async Task SalvarAsync(CancellationToken cancellationToken)
    {
        if (_segurosPendentes.Count == 0)
        {
            return;
        }

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        const string insertVeiculo = """
            INSERT INTO Veiculos (Id, Valor, MarcaModelo)
            VALUES (@Id, @Valor, @MarcaModelo);
            """;

        const string insertSegurado = """
            INSERT INTO Segurados (Id, Nome, Cpf, Idade)
            VALUES (@Id, @Nome, @Cpf, @Idade);
            """;

        const string insertSeguro = """
            INSERT INTO Seguros (
                Id,
                VeiculoId,
                SeguradoId,
                TaxaRisco,
                PremioRisco,
                PremioPuro,
                PremioComercial,
                CriadoEmUtc)
            VALUES (
                @Id,
                @VeiculoId,
                @SeguradoId,
                @TaxaRisco,
                @PremioRisco,
                @PremioPuro,
                @PremioComercial,
                @CriadoEmUtc);
            """;

        foreach (var seguro in _segurosPendentes)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                insertVeiculo,
                new
                {
                    Id = seguro.Veiculo.Id.ToString(),
                    seguro.Veiculo.Valor,
                    seguro.Veiculo.MarcaModelo
                },
                transaction,
                cancellationToken: cancellationToken));

            await connection.ExecuteAsync(new CommandDefinition(
                insertSegurado,
                new
                {
                    Id = seguro.Segurado.Id.ToString(),
                    seguro.Segurado.Nome,
                    seguro.Segurado.Cpf,
                    seguro.Segurado.Idade
                },
                transaction,
                cancellationToken: cancellationToken));

            await connection.ExecuteAsync(new CommandDefinition(
                insertSeguro,
                new
                {
                    Id = seguro.Id.ToString(),
                    VeiculoId = seguro.VeiculoId.ToString(),
                    SeguradoId = seguro.SeguradoId.ToString(),
                    seguro.TaxaRisco,
                    seguro.PremioRisco,
                    seguro.PremioPuro,
                    seguro.PremioComercial,
                    CriadoEmUtc = seguro.CriadoEmUtc.ToString("O")
                },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
        _segurosPendentes.Clear();
    }

    private static Seguro Mapear(SeguroRow row)
    {
        var veiculo = Veiculo.Rehydrate(
            Guid.Parse(row.VeiculoId),
            row.VeiculoValor,
            row.VeiculoMarcaModelo);

        var segurado = Segurado.Rehydrate(
            Guid.Parse(row.SeguradoId),
            row.SeguradoNome,
            row.SeguradoCpf,
            row.SeguradoIdade);

        return Seguro.Rehydrate(
            Guid.Parse(row.Id),
            veiculo,
            segurado,
            row.TaxaRisco,
            row.PremioRisco,
            row.PremioPuro,
            row.PremioComercial,
            DateTime.Parse(row.CriadoEmUtc, null, System.Globalization.DateTimeStyles.RoundtripKind));
    }

    private sealed class SeguroRow
    {
        public string Id { get; init; } = string.Empty;
        public string VeiculoId { get; init; } = string.Empty;
        public string SeguradoId { get; init; } = string.Empty;
        public decimal TaxaRisco { get; init; }
        public decimal PremioRisco { get; init; }
        public decimal PremioPuro { get; init; }
        public decimal PremioComercial { get; init; }
        public string CriadoEmUtc { get; init; } = string.Empty;
        public decimal VeiculoValor { get; init; }
        public string VeiculoMarcaModelo { get; init; } = string.Empty;
        public string SeguradoNome { get; init; } = string.Empty;
        public string SeguradoCpf { get; init; } = string.Empty;
        public int SeguradoIdade { get; init; }
    }
}
