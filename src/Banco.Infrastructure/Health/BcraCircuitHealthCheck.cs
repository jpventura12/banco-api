using Microsoft.Extensions.Diagnostics.HealthChecks;
using Polly.CircuitBreaker;

namespace Banco.Infrastructure.Health;

/// <summary>
/// Health check que refleja el estado del circuit breaker hacia el BCRA (§11).
/// Lee la MISMA instancia del breaker que protege las llamadas reales.
/// </summary>
public class BcraCircuitHealthCheck : IHealthCheck
{
    private readonly ICircuitBreakerPolicy _breaker;

    public BcraCircuitHealthCheck(ICircuitBreakerPolicy breaker)
    {
        _breaker = breaker;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var result = _breaker.CircuitState switch
        {
            CircuitState.Closed   => HealthCheckResult.Healthy("Circuito BCRA cerrado."),
            CircuitState.HalfOpen => HealthCheckResult.Degraded("Circuito BCRA en prueba (half-open)."),
            _                     => HealthCheckResult.Unhealthy($"Circuito BCRA abierto ({_breaker.CircuitState}).")
        };

        return Task.FromResult(result);
    }
}
