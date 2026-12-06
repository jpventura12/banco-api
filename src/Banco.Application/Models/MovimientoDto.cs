namespace Banco.Application.Models;

/// <summary>Movimiento en el detalle de una cuenta (endpoint 3).</summary>
public class MovimientoDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    /// <summary>Importe con signo: positivo = crédito, negativo = débito.</summary>
    public decimal Importe { get; set; }
}
