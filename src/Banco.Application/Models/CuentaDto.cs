namespace Banco.Application.Models;

/// <summary>Cuenta que acompaña al detalle del cliente (endpoint 2).</summary>
public class CuentaDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string CodSucursal { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
}
