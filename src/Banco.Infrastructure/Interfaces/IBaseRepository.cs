using Microsoft.Data.Sqlite;

namespace Banco.Infrastructure.Interfaces;

/// <summary>
/// Contrato base de los repositorios: entrega la conexión y maneja transacciones.
/// Vive en Infrastructure porque expone tipos del proveedor de datos (SQLite).
/// </summary>
public interface IBaseRepository
{
    SqliteConnection GetDBConn();
    SqliteTransaction BeginTransaction();
    void CommitTransaction(SqliteTransaction transaction);
    void RollbackTransaction(SqliteTransaction transaction);
}
