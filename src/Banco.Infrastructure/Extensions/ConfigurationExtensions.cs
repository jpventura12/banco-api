using Banco.Application.Configurations;
using Banco.Application.Interfaces;
using Banco.Infrastructure.Bcra;
using Banco.Infrastructure.Data;
using Banco.Infrastructure.Health;
using Banco.Infrastructure.Repositories;
using Banco.Infrastructure.Services;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace Banco.Infrastructure.Extensions;

/// <summary>
/// Composition root de la capa Infrastructure: Options, datos (Dapper/SQLite),
/// cache en memoria y cliente del BCRA con resiliencia (Polly).
/// </summary>
public static class ConfigurationExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Dapper mapea columnas snake_case (created_at) a propiedades PascalCase (CreatedAt).
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        // SQLite devuelve los DECIMAL como entero o real según el valor guardado;
        // este handler los normaliza a decimal para que el mapeo no falle.
        SqlMapper.AddTypeHandler(new SqliteDecimalTypeHandler());

        // Options (Options Pattern).
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.Key));
        services.Configure<BcraOptions>(configuration.GetSection(BcraOptions.Key));
        services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.Key));

        // Cache en memoria (copiado del molde).
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, MemoryCacheService>();

        // Cliente del BCRA: HttpClient tipado + resiliencia con Polly (§11).
        var bcraOptions = configuration.GetSection(BcraOptions.Key).Get<BcraOptions>() ?? new BcraOptions();
        services.AddTransient<CorrelationIdHandler>();           // los DelegatingHandler van como transient

        // Breaker como UNA sola instancia compartida: la usan el HttpClient (protección real)
        // y el health check (para reflejar el estado del circuito, §11).
        var circuitBreaker = CircuitBreakerPolicy(bcraOptions);
        services.AddSingleton<ICircuitBreakerPolicy>((ICircuitBreakerPolicy)circuitBreaker);

        services
            .AddHttpClient<IBcraService, BcraService>(client =>
            {
                client.BaseAddress = new Uri(bcraOptions.BaseAddress);
            })
            .AddHttpMessageHandler<CorrelationIdHandler>()       // propaga el X-Correlation-ID al BCRA (§12)
            .AddPolicyHandler(RetryPolicy(bcraOptions))          // reintentos (transitorios)
            .AddPolicyHandler(circuitBreaker)                    // corta si falla seguido (misma instancia que el health check)
            .AddPolicyHandler(TimeoutPolicy(bcraOptions));       // timeout por intento

        // Health checks (§7, §11): base SQLite + estado del circuito del BCRA.
        services.AddHealthChecks()
            .AddCheck<SqliteHealthCheck>("sqlite")
            .AddCheck<BcraCircuitHealthCheck>("bcra-circuit");

        // Repositorios (Dapper + SQLite).
        services
            .AddScoped<IClienteRepository, ClienteRepository>()
            .AddScoped<ICuentaRepository, CuentaRepository>()
            .AddScoped<IMovimientoRepository, MovimientoRepository>();

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> RetryPolicy(BcraOptions o) =>
        HttpPolicyExtensions
            .HandleTransientHttpError()                 // 5xx y 408
            .Or<TimeoutRejectedException>()             // timeout de Polly
            .WaitAndRetryAsync(o.RetryCount, intento => TimeSpan.FromMilliseconds(200 * intento));

    private static IAsyncPolicy<HttpResponseMessage> CircuitBreakerPolicy(BcraOptions o) =>
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutRejectedException>()      // un BCRA lento también abre el circuito (§11)
            .CircuitBreakerAsync(o.CircuitBreakerFailures, TimeSpan.FromSeconds(o.CircuitBreakerDurationSeconds));

    private static IAsyncPolicy<HttpResponseMessage> TimeoutPolicy(BcraOptions o) =>
        Policy.TimeoutAsync<HttpResponseMessage>(o.TimeoutSeconds);
}
