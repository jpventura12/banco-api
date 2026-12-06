using Banco.Application.Interfaces;
using Banco.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Banco.Application.Extensions;

/// <summary>
/// Composition root de la capa Application: registra los services.
/// Repos, cliente del BCRA, cache y Options se registran en AddInfrastructure.
/// </summary>
public static class ConfigurationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services
            .AddScoped<IClientesService, ClientesService>()
            .AddScoped<ICuentasService, CuentasService>()
            .AddScoped<IRequestContext, RequestContext>();
    }
}
