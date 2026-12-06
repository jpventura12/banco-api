using Banco.Application.Exceptions;
using Banco.Application.Interfaces;
using Banco.Application.Models;
using Banco.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Banco.Application.Services;

/// <summary>Casos de uso de clientes (endpoints 1 y 2).</summary>
public class ClientesService : IClientesService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICuentaRepository _cuentaRepository;
    private readonly IBcraService _bcraService;
    private readonly ILogger<ClientesService> _logger;

    public ClientesService(
        IClienteRepository clienteRepository,
        ICuentaRepository cuentaRepository,
        IBcraService bcraService,
        ILogger<ClientesService> logger)
    {
        _clienteRepository = clienteRepository;
        _cuentaRepository = cuentaRepository;
        _bcraService = bcraService;
        _logger = logger;
    }

    public async Task<IEnumerable<ClienteDto>> ListarAsync()
    {
        var clientes = await _clienteRepository.ListarAsync();
        return clientes.Select(MapearCliente).ToList();
    }

    public async Task<ClienteDetalleDto> ObtenerPorCuitAsync(string cuit)
    {
        var cliente = await _clienteRepository.ObtenerPorCuitAsync(cuit);
        if (cliente is null)
        {
            _logger.LogWarning("No se encontró el cliente con CUIT {Cuit}", cuit);
            throw new RecursoNoEncontradoException($"No se encontró el cliente con CUIT {cuit}.");
        }

        var cuentas = await _cuentaRepository.ListarPorClienteAsync(cliente.Id);
        var situacion = await _bcraService.ObtenerSituacionAsync(cuit);

        return new ClienteDetalleDto
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Apellido = cliente.Apellido,
            Cuit = cliente.Cuit,
            Cuentas = cuentas.Select(MapearCuenta).ToList(),
            SituacionBcra = situacion
        };
    }

    private static ClienteDto MapearCliente(Cliente c) => new()
    {
        Id = c.Id,
        Nombre = c.Nombre,
        Apellido = c.Apellido,
        Cuit = c.Cuit
    };

    private static CuentaDto MapearCuenta(Cuenta c) => new()
    {
        Id = c.Id,
        Numero = c.Numero,
        CodSucursal = c.CodSucursal,
        Saldo = c.Saldo
    };
}
