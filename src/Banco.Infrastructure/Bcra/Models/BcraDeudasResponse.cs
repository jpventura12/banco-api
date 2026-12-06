namespace Banco.Infrastructure.Bcra.Models;

// Modelos internos de Infrastructure que reflejan la respuesta JSON del BCRA.
// Solo se incluyen los campos que usamos; Newtonsoft ignora el resto.
// No se exponen hacia afuera: BcraService los traduce a SituacionBcraDto (Application).

public class BcraDeudasResponse
{
    public int Status { get; set; }
    public BcraResultados? Results { get; set; }
}

public class BcraResultados
{
    public long Identificacion { get; set; }
    public string? Denominacion { get; set; }
    public List<BcraPeriodo>? Periodos { get; set; }
}

public class BcraPeriodo
{
    public string? Periodo { get; set; }
    public List<BcraEntidad>? Entidades { get; set; }
}

public class BcraEntidad
{
    public string Entidad { get; set; } = string.Empty;
    public int Situacion { get; set; }
    public decimal Monto { get; set; }
}
