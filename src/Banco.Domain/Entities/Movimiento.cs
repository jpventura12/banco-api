namespace Banco.Domain.Entities;

/// <summary>
/// Movimiento (débito o crédito) de una cuenta. Mapea la tabla Movimientos.
/// </summary>
public class Movimiento
{
    public int Id { get; set; }

    /// <summary>FK a la cuenta (Cuentas.id).</summary>
    public int IdCuenta { get; set; }

    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    /// <summary>Importe con signo: positivo = crédito, negativo = débito.</summary>
    public decimal Importe { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
