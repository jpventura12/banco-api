using Banco.Application.Configurations;
using Banco.Infrastructure.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace Banco.Infrastructure.Repositories;

/// <summary>
/// Base de todos los repositorios: abre la conexión a SQLite y maneja transacciones.
/// Las transacciones aún no se usan (la API es de solo lectura), pero quedan listas
/// para cuando se agreguen operaciones de escritura.
/// </summary>
public class BaseRepository : IBaseRepository
{
    private readonly string _connString;

    public BaseRepository(IOptions<DatabaseOptions> options)
    {
        _connString = options.Value.ConnectionString;
    }

    public SqliteConnection GetDBConn()
    {
        var conn = new SqliteConnection(_connString);
        conn.Open();
        return conn;
    }

    public SqliteTransaction BeginTransaction()
    {
        var conn = GetDBConn();
        return (SqliteTransaction)conn.BeginTransaction();
    }

    public void CommitTransaction(SqliteTransaction transaction)
    {
        var conn = transaction.Connection;
        try
        {
            transaction.Commit();
        }
        finally
        {
            transaction.Dispose();
            if (conn != null)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }

    public void RollbackTransaction(SqliteTransaction transaction)
    {
        var conn = transaction.Connection;
        try
        {
            transaction.Rollback();
        }
        finally
        {
            transaction.Dispose();
            if (conn != null)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }
}
