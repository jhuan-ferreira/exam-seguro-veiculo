using Dapper;

namespace SeguroVeiculos.Infrastructure.Persistence;

public sealed class DatabaseInitializer
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public DatabaseInitializer(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            PRAGMA foreign_keys = ON;

            CREATE TABLE IF NOT EXISTS Veiculos (
                Id TEXT NOT NULL PRIMARY KEY,
                Valor NUMERIC NOT NULL,
                MarcaModelo TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Segurados (
                Id TEXT NOT NULL PRIMARY KEY,
                Nome TEXT NOT NULL,
                Cpf TEXT NOT NULL,
                Idade INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Seguros (
                Id TEXT NOT NULL PRIMARY KEY,
                VeiculoId TEXT NOT NULL,
                SeguradoId TEXT NOT NULL,
                TaxaRisco NUMERIC NOT NULL,
                PremioRisco NUMERIC NOT NULL,
                PremioPuro NUMERIC NOT NULL,
                PremioComercial NUMERIC NOT NULL,
                CriadoEmUtc TEXT NOT NULL,
                CONSTRAINT FK_Seguros_Veiculos FOREIGN KEY (VeiculoId) REFERENCES Veiculos (Id) ON DELETE CASCADE,
                CONSTRAINT FK_Seguros_Segurados FOREIGN KEY (SeguradoId) REFERENCES Segurados (Id) ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS IX_Seguros_VeiculoId ON Seguros (VeiculoId);
            CREATE INDEX IF NOT EXISTS IX_Seguros_SeguradoId ON Seguros (SeguradoId);
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }
}
