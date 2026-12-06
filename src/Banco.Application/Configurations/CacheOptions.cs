namespace Banco.Application.Configurations;

/// <summary>
/// Configuración del cache en memoria (consigna §6).
/// Se enlaza con la sección "Cache" de la configuración (Options Pattern).
/// </summary>
public class CacheOptions
{
    public const string Key = "Cache";

    /// <summary>Expiración de la situación del BCRA cacheada por CUIT, en segundos.</summary>
    public int BcraExpirationSeconds { get; set; } = 300;
}
