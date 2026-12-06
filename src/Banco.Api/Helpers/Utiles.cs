namespace Banco.Api.Helpers;

public static class Utiles
{
    /// <summary>
    /// Devuelve el correlation id de la request (puesto por CorrelationIdMiddleware
    /// en HttpContext.Items). Si no está, usa la fecha/hora como respaldo.
    /// </summary>
    public static string GetTrackingNumber(HttpContext httpContext)
    {
        string correlationId = DateTime.Now.ToString();

        if (httpContext.Items.TryGetValue("x-correlation-id", out var coId))
        {
            if (!string.IsNullOrWhiteSpace(coId?.ToString()))
            {
                correlationId = coId!.ToString()!;
            }
        }

        return correlationId;
    }
}
