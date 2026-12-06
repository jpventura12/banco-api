namespace Banco.Application.Models;

/// <summary>Datos de una cuenta y sus movimientos (endpoint 3).</summary>
public class CuentaDetalleDto
{
    public int Id { get; set; }
    public int IdCliente { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string CodSucursal { get; set; } = string.Empty;
    public decimal Saldo { get; set; }

    public List<MovimientoDto> Movimientos { get; set; } = new();
}
