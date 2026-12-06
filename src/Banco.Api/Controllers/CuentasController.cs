using Banco.Api.Helpers;
using Banco.Application.Interfaces;
using Banco.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/cuentas")]
public class CuentasController : ControllerBase
{
    private readonly ICuentasService _cuentasService;
    private readonly IRequestContext _requestContext;
    private readonly ILogger<CuentasController> _logger;

    public CuentasController(
        ICuentasService cuentasService,
        IRequestContext requestContext,
        ILogger<CuentasController> logger)
    {
        _cuentasService = cuentasService;
        _requestContext = requestContext;
        _logger = logger;
    }

    /// <summary>Endpoint 3: datos de una cuenta y sus movimientos.</summary>
    [ProducesResponseType<CuentaDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerConMovimientos(int id)
    {
        _requestContext.TrackingNumber = Utiles.GetTrackingNumber(HttpContext);
        _logger.LogInformation("Solicitud recibida - cuenta {Id} con movimientos", id);

        var cuenta = await _cuentasService.ObtenerConMovimientosAsync(id);
        return Ok(cuenta);
    }
}
