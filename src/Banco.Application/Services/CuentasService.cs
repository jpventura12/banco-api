using Banco.Application.Exceptions;
using Banco.Application.Interfaces;
using Banco.Application.Models;
using Banco.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Banco.Application.Services;

/// <summary>Casos de uso de cuentas (endpoint 3).</summary>
public class CuentasService : ICuentasService
{
    private readonly ICuentaRepository _cuentaRepository;
    private readonly IMovimientoRepository _movimientoRepository;
    private readonly ILogger<CuentasService> _logger;

    public CuentasService(
        ICuentaRepository cuentaRepository,
        IMovimientoRepository movimientoRepository,
        ILogger<CuentasService> logger)
    {
        _cuentaRepository = cuentaRepository;
        _movimientoRepository = movimientoRepository;
        _logger = logger;
    }

    public async Task<CuentaDetalleDto> ObtenerConMovimientosAsync(int id)
    {
        var cuenta = await _cuentaRepository.ObtenerPorIdAsync(id);
        if (cuenta is null)
        {
            _logger.LogWarning("No se encontró la cuenta con id {Id}", id);
            throw new RecursoNoEncontradoException($"No se encontró la cuenta con id {id}.");
        }

        var movimientos = await _movimientoRepository.ListarPorCuentaAsync(id);

        return new CuentaDetalleDto
        {
            Id = cuenta.Id,
            IdCliente = cuenta.IdCliente,
            Numero = cuenta.Numero,
            CodSucursal = cuenta.CodSucursal,
            Saldo = cuenta.Saldo,
            Movimientos = movimientos.Select(MapearMovimiento).ToList()
        };
    }

    private static MovimientoDto MapearMovimiento(Movimiento m) => new()
    {
        Id = m.Id,
        Fecha = m.Fecha,
        Tipo = m.Tipo,
        Descripcion = m.Descripcion,
        Importe = m.Importe
    };
}
