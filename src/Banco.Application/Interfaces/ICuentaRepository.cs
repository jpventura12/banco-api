using Banco.Domain.Entities;

namespace Banco.Application.Interfaces;

/// <summary>Acceso a datos de cuentas. Implementación en Infrastructure (Etapa 5).</summary>
public interface ICuentaRepository
{
    Task<Cuenta?> ObtenerPorIdAsync(int id);
    Task<IEnumerable<Cuenta>> ListarPorClienteAsync(int idCliente);
}
