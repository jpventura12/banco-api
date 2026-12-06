namespace Banco.Application.Models;

/// <summary>Cliente por CUIT, con sus cuentas y la situación del BCRA (endpoint 2).</summary>
public class ClienteDetalleDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Apellido { get; set; }
    public string Cuit { get; set; } = string.Empty;

    public List<CuentaDto> Cuentas { get; set; } = new();
    public SituacionBcraDto? SituacionBcra { get; set; }
}
