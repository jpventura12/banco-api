namespace Banco.Application.Configurations;

/// <summary>
/// Configuración del acceso a datos. Se enlaza con la sección "Database"
/// de la configuración (Options Pattern).
/// </summary>
public class DatabaseOptions
{
    public const string Key = "Database";

    /// <summary>Cadena de conexión a la base (SQLite).</summary>
    public string ConnectionString { get; set; } = string.Empty;
}
