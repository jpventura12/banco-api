namespace Banco.Domain.Entities;

/// <summary>
/// Cuenta bancaria de un cliente. Mapea la tabla Cuentas.
/// </summary>
public class Cuenta
{
    public int Id { get; set; }

    /// <summary>FK al cliente dueño de la cuenta (Clientes.id).</summary>
    public int IdCliente { get; set; }

    public string Numero { get; set; } = string.Empty;
    public string CodSucursal { get; set; } = string.Empty;
    public decimal Saldo { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
