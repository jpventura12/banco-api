using Banco.Application.Configurations;
using Banco.Application.Interfaces;
using Banco.Domain.Entities;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Banco.Infrastructure.Repositories;

public class ClienteRepository : BaseRepository, IClienteRepository
{
    private readonly ILogger<ClienteRepository> _logger;

    public ClienteRepository(IOptions<DatabaseOptions> options, ILogger<ClienteRepository> logger)
        : base(options)
    {
        _logger = logger;
    }

    #region SQL
    // SQLite no tiene stored procedures: el SQL va centralizado acá (equivale a la
    // región de nombres de SP del molde). Si el proyecto migra a SQL Server, cada
    // query se traslada a un SP de forma mecánica.
    private const string SqlListar =
        "SELECT id, nombre, apellido, cuit, created_at, updated_at FROM Clientes ORDER BY id;";

    private const string SqlPorCuit =
        "SELECT id, nombre, apellido, cuit, created_at, updated_at FROM Clientes WHERE cuit = @cuit;";
    #endregion

    public async Task<IEnumerable<Cliente>> ListarAsync()
    {
        _logger.LogInformation("SQL: {Sql}", SqlListar);
        using var conn = GetDBConn();
        return await conn.QueryAsync<Cliente>(SqlListar);
    }

    public async Task<Cliente?> ObtenerPorCuitAsync(string cuit)
    {
        _logger.LogInformation("SQL: {Sql} | params: {@Params}", SqlPorCuit, new { cuit });
        using var conn = GetDBConn();
        return await conn.QueryFirstOrDefaultAsync<Cliente>(SqlPorCuit, new { cuit });
    }
}
