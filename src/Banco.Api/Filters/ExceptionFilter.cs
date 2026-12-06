using System.ComponentModel.DataAnnotations;
using System.Net;
using Banco.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Banco.Api.Filters;

/// <summary>
/// Filtro global de excepciones. Traduce la excepción a un status HTTP y responde
/// siempre con el formato { mensajeError: { error, trackingNumber } }.
/// </summary>
public class ExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ExceptionFilter> _logger;

    public ExceptionFilter(ILogger<ExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var ex = context.Exception;

        var trackingNumber = "No se pudo asignar una id";
        if (context.HttpContext.Items.TryGetValue("x-correlation-id", out var coId)
            && !string.IsNullOrEmpty(coId?.ToString()))
        {
            trackingNumber = coId!.ToString()!;
        }

        var statusCode = ex switch
        {
            RecursoNoEncontradoException => HttpStatusCode.NotFound,
            ValidationException => HttpStatusCode.BadRequest,
            _ => HttpStatusCode.InternalServerError
        };

        var request = context.HttpContext.Request;
        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(ex, "Error no controlado en {Method} {Path}", request.Method, request.Path);
        }
        else
        {
            _logger.LogWarning("{Status} en {Method} {Path}: {Message}",
                (int)statusCode, request.Method, request.Path, ex.Message);
        }

        context.Result = new JsonResult(new
        {
            mensajeError = new
            {
                error = ex.Message,
                trackingNumber
            }
        })
        {
            StatusCode = (int)statusCode
        };

        context.ExceptionHandled = true;
    }
}
