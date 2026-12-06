using Banco.Domain.Entities;

namespace Banco.Application.Interfaces;

/// <summary>Acceso a datos de movimientos. Implementación en Infrastructure (Etapa 5).</summary>
public interface IMovimientoRepository
{
    Task<IEnumerable<Movimiento>> ListarPorCuentaAsync(int idCuenta);
}
