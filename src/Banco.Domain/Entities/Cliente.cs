namespace Banco.Domain.Entities;

/// <summary>
/// Cliente del banco (persona física o jurídica). Mapea la tabla Clientes.
/// </summary>
public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Apellido. Null para personas jurídicas.</summary>
    public string? Apellido { get; set; }

    /// <summary>CUIT de 11 dígitos numéricos (sin guiones).</summary>
    public string Cuit { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
