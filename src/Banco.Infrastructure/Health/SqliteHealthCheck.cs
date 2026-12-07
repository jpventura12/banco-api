using Banco.Application.Configurations;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Banco.Infrastructure.Health;

/// <summary>
/// Health check de la base: abre la conexión SQLite y ejecuta un SELECT 1.
/// Reporta el estado del servicio "base de datos" (§7).
/// </summary>
public class SqliteHealthCheck : IHealthCheck
{
    private readonly DatabaseOptions _options;

    public SqliteHealthCheck(IOptions<DatabaseOptions> options)
    {
        _options = options.Value;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using var conn = new SqliteConnection(_options.ConnectionString);
            await conn.OpenAsync(cancellationToken);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1;";
            await cmd.ExecuteScalarAsync(cancellationToken);
            return HealthCheckResult.Healthy("Base SQLite accesible.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Base SQLite inaccesible.", ex);
        }
    }
}
