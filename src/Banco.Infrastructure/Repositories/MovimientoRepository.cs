using Banco.Application.Configurations;
using Banco.Application.Interfaces;
using Banco.Domain.Entities;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Banco.Infrastructure.Repositories;

public class MovimientoRepository : BaseRepository, IMovimientoRepository
{
    private readonly ILogger<MovimientoRepository> _logger;

    public MovimientoRepository(IOptions<DatabaseOptions> options, ILogger<MovimientoRepository> logger)
        : base(options)
    {
        _logger = logger;
    }

    #region SQL
    private const string SqlPorCuenta =
        "SELECT id, idCuenta, fecha, tipo, descripcion, importe, created_at, updated_at " +
        "FROM Movimientos WHERE idCuenta = @idCuenta ORDER BY fecha;";
    #endregion

    public async Task<IEnumerable<Movimiento>> ListarPorCuentaAsync(int idCuenta)
    {
        _logger.LogInformation("SQL: {Sql} | params: {@Params}", SqlPorCuenta, new { idCuenta });
        using var conn = GetDBConn();
        return await conn.QueryAsync<Movimiento>(SqlPorCuenta, new { idCuenta });
    }
}
