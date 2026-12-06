using Banco.Application.Models;

namespace Banco.Application.Interfaces;

/// <summary>Casos de uso de cuentas. Implementación en Services (Etapa 4b).</summary>
public interface ICuentasService
{
    /// <summary>Endpoint 3: datos de una cuenta y sus movimientos.</summary>
    Task<CuentaDetalleDto> ObtenerConMovimientosAsync(int id);
}
