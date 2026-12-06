using Banco.Application.Configurations;
using Banco.Application.Interfaces;
using Banco.Infrastructure.Repositories;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Banco.Infrastructure.Extensions;

/// <summary>
/// Composition root de la capa Infrastructure: Options, acceso a datos y repositorios.
/// (En la Etapa 6 se suman el cache, el cliente del BCRA con Polly y el health check.)
/// </summary>
public static class ConfigurationExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Dapper mapea columnas snake_case (created_at) a propiedades PascalCase (CreatedAt).
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.Key));

        return services
            .AddScoped<IClienteRepository, ClienteRepository>()
            .AddScoped<ICuentaRepository, CuentaRepository>()
            .AddScoped<IMovimientoRepository, MovimientoRepository>();
    }
}
