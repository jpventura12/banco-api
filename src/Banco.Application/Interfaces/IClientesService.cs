using Banco.Application.Models;

namespace Banco.Application.Interfaces;

/// <summary>Casos de uso de clientes. Implementación en Services (Etapa 4b).</summary>
public interface IClientesService
{
    /// <summary>Endpoint 1: listado de clientes.</summary>
    Task<IEnumerable<ClienteDto>> ListarAsync();

    /// <summary>Endpoint 2: cliente por CUIT, con sus cuentas y la situación del BCRA.</summary>
    Task<ClienteDetalleDto> ObtenerPorCuitAsync(string cuit);
}
