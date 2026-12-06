using Banco.Domain.Entities;

namespace Banco.Application.Interfaces;

/// <summary>Acceso a datos de clientes. Implementación en Infrastructure (Etapa 5).</summary>
public interface IClienteRepository
{
    Task<IEnumerable<Cliente>> ListarAsync();
    Task<Cliente?> ObtenerPorCuitAsync(string cuit);
}
