using Serilog.Context;

namespace Banco.Api.Helpers;

/// <summary>
/// Empuja el nombre del controller a LogContext para enriquecer los logs. (copiado del molde)
/// </summary>
public class ControllerLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public ControllerLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var routeData = context.GetRouteData();
        var controllerName = routeData.Values["controller"]?.ToString() ?? "Unknown";

        using (LogContext.PushProperty("ControllerName", controllerName))
        {
            await _next(context);
        }
    }
}
