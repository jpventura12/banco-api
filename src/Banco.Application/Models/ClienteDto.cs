namespace Banco.Application.Models;

/// <summary>Cliente en el listado (endpoint 1).</summary>
public class ClienteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Apellido { get; set; }
    public string Cuit { get; set; } = string.Empty;
}
