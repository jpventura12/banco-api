namespace Banco.Application.Models;

/// <summary>
/// Una deuda informada por el BCRA (una entidad financiera, su situación y monto).
/// NOTA: los campos finales se ajustan en la Etapa 6 contra la respuesta real del BCRA.
/// </summary>
public class DeudaBcraDto
{
    public string Entidad { get; set; } = string.Empty;

    /// <summary>Situación crediticia 1 a 5 (1 = normal, 5 = irrecuperable).</summary>
    public int Situacion { get; set; }

    public decimal Monto { get; set; }
}
