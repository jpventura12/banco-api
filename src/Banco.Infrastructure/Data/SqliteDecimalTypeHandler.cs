using System.Data;
using System.Globalization;
using Dapper;

namespace Banco.Infrastructure.Data;

/// <summary>
/// SQLite tiene tipado dinámico: una columna DECIMAL puede devolver un valor como
/// entero (612500) o como real (1445810.75) según cómo se guardó. Eso hace fallar el
/// mapeo por defecto de Dapper cuando conviven ambos en la misma consulta.
/// Este handler convierte cualquier número a decimal de forma uniforme.
/// </summary>
public class SqliteDecimalTypeHandler : SqlMapper.TypeHandler<decimal>
{
    public override decimal Parse(object value) =>
        Convert.ToDecimal(value, CultureInfo.InvariantCulture);

    public override void SetValue(IDbDataParameter parameter, decimal value) =>
        parameter.Value = value;
}
