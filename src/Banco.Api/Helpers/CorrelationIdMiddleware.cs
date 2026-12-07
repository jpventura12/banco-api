using Serilog.Context;

namespace Banco.Api.Helpers;

/// <summary>
/// Toma (o genera) el correlation id, lo guarda en HttpContext.Items, lo devuelve
/// en el header de respuesta y lo empuja a LogContext para que aparezca en todos
/// los logs de la request. (§12)
/// </summary>
public class CorrelationIdMiddleware
{
    private const string HeaderKey = "x-correlation-id";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        // Lee el header X-Correlation-ID entrante (§12); si no viene, genera un GUID nuevo.
        var correlationId = context.Request.Headers[HeaderKey].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Guid.NewGuid().ToString();
        }

        context.Items[HeaderKey] = correlationId;
        context.Response.Headers.Append(HeaderKey, correlationId);

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
