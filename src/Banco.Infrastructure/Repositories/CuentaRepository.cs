using Banco.Application.Configurations;
using Banco.Application.Interfaces;
using Banco.Domain.Entities;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Banco.Infrastructure.Repositories;

public class CuentaRepository : BaseRepository, ICuentaRepository
{
    private readonly ILogger<CuentaRepository> _logger;

    public CuentaRepository(IOptions<DatabaseOptions> options, ILogger<CuentaRepository> logger)
        : base(options)
    {
        _logger = logger;
    }

    #region SQL
    private const string SqlPorId =
        "SELECT id, idCliente, numero, codSucursal, saldo, created_at, updated_at " +
        "FROM Cuentas WHERE id = @id;";

    private const string SqlPorCliente =
        "SELECT id, idCliente, numero, codSucursal, saldo, created_at, updated_at " +
        "FROM Cuentas WHERE idCliente = @idCliente ORDER BY id;";
    #endregion

    public async Task<Cuenta?> ObtenerPorIdAsync(int id)
    {
        _logger.LogInformation("SQL: {Sql} | params: {@Params}", SqlPorId, new { id });
        using var conn = GetDBConn();
        return await conn.QueryFirstOrDefaultAsync<Cuenta>(SqlPorId, new { id });
    }

    public async Task<IEnumerable<Cuenta>> ListarPorClienteAsync(int idCliente)
    {
        _logger.LogInformation("SQL: {Sql} | params: {@Params}", SqlPorCliente, new { idCliente });
        using var conn = GetDBConn();
        return await conn.QueryAsync<Cuenta>(SqlPorCliente, new { idCliente });
    }
}
