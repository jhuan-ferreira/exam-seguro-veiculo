using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Infrastructure.Persistence;
using SeguroVeiculos.Infrastructure.Repository;

namespace SeguroVeiculos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=seguro-veiculos.db";

        services.AddSingleton(new SqliteConnectionFactory(connectionString));
        services.AddSingleton<DatabaseInitializer>();
        services.AddScoped<ISeguroRepository, SeguroRepository>();

        return services;
    }
}
