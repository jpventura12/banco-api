using System.Diagnostics;
using System.Text.Json;
using Banco.Api.Helpers;
using Banco.Application.Interfaces;
using Banco.Application.Models;
using Banco.Application.Validations;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClientesService _clientesService;
    private readonly IRequestContext _requestContext;
    private readonly ILogger<ClientesController> _logger;

    public ClientesController(
        IClientesService clientesService,
        IRequestContext requestContext,
        ILogger<ClientesController> logger)
    {
        _clientesService = clientesService;
        _requestContext = requestContext;
        _logger = logger;
    }

    /// <summary>Endpoint 1: listado de clientes.</summary>
    [ProducesResponseType<IEnumerable<ClienteDto>>(StatusCodes.Status200OK)]
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var sw = Stopwatch.StartNew();
        _requestContext.TrackingNumber = Utiles.GetTrackingNumber(HttpContext);
        _logger.LogInformation("Solicitud recibida - listar clientes");

        var clientes = await _clientesService.ListarAsync();

        _logger.LogInformation("Solicitud completada en {Ms} ms - listar clientes", sw.ElapsedMilliseconds);
        _logger.LogDebug("Respuesta enviada: {Response}", JsonSerializer.Serialize(clientes));
        return Ok(clientes);
    }

    /// <summary>Endpoint 2: cliente por CUIT, con cuentas y situación del BCRA.</summary>
    [ProducesResponseType<ClienteDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{cuit}")]
    public async Task<IActionResult> ObtenerPorCuit([FromRoute][Cuit] string cuit)
    {
        var sw = Stopwatch.StartNew();
        _requestContext.TrackingNumber = Utiles.GetTrackingNumber(HttpContext);
        _logger.LogInformation("Solicitud recibida - cliente por CUIT {Cuit}", cuit);

        var cliente = await _clientesService.ObtenerPorCuitAsync(cuit.Trim());

        _logger.LogInformation("Solicitud completada en {Ms} ms - cliente por CUIT {Cuit}", sw.ElapsedMilliseconds, cuit);
        _logger.LogDebug("Respuesta enviada: {Response}", JsonSerializer.Serialize(cliente));
        return Ok(cliente);
    }
}
