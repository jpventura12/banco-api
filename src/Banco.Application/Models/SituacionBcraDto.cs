namespace Banco.Application.Models;

/// <summary>
/// Situación crediticia de un CUIT en la Central de Deudores del BCRA.
/// </summary>
public class SituacionBcraDto
{
    public string Cuit { get; set; } = string.Empty;
    public string? Denominacion { get; set; }

    /// <summary>
    /// True si se pudo consultar el BCRA (aunque no tenga deudas). False cuando el BCRA
    /// estuvo caído y se devolvió una situación degradada (fallback, §11).
    /// </summary>
    public bool Disponible { get; set; }

    /// <summary>False cuando el BCRA responde 404 (CUIT sin registros).</summary>
    public bool TieneRegistros { get; set; }

    public List<DeudaBcraDto> Deudas { get; set; } = new();
}
