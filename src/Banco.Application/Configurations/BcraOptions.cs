namespace Banco.Application.Configurations;

/// <summary>
/// Configuración del cliente del BCRA y su resiliencia (consigna §11).
/// Se enlaza con la sección "Bcra" de la configuración (Options Pattern).
/// </summary>
public class BcraOptions
{
    public const string Key = "Bcra";

    /// <summary>URL base de la API de la Central de Deudores del BCRA.</summary>
    public string BaseAddress { get; set; } = string.Empty;

    /// <summary>Timeout por intento, en segundos.</summary>
    public int TimeoutSeconds { get; set; } = 5;

    /// <summary>Cantidad de reintentos ante fallas transitorias (§11).</summary>
    public int RetryCount { get; set; } = 3;

    /// <summary>Cantidad de fallas consecutivas que abren el circuito.</summary>
    public int CircuitBreakerFailures { get; set; } = 5;

    /// <summary>Tiempo que el circuito permanece abierto, en segundos.</summary>
    public int CircuitBreakerDurationSeconds { get; set; } = 30;
}
