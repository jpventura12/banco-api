namespace Banco.Application.Models;

/// <summary>
/// Situación crediticia de un CUIT en la Central de Deudores del BCRA.
/// NOTA: la forma final se ajusta en la Etapa 6 contra la respuesta real del BCRA.
/// </summary>
public class SituacionBcraDto
{
    public string Cuit { get; set; } = string.Empty;
    public string? Denominacion { get; set; }

    /// <summary>False cuando el BCRA responde 404 (CUIT sin registros).</summary>
    public bool TieneRegistros { get; set; }

    public List<DeudaBcraDto> Deudas { get; set; } = new();
}
