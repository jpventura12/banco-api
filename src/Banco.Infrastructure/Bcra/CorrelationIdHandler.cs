using Microsoft.AspNetCore.Http;

namespace Banco.Infrastructure.Bcra;

/// <summary>
/// DelegatingHandler que agrega el X-Correlation-ID a cada llamada saliente al BCRA,
/// tomándolo del request actual para que la traza sea de punta a punta (§12).
/// </summary>
public class CorrelationIdHandler : DelegatingHandler
{
    private const string HeaderKey = "x-correlation-id";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationIdHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var correlationId = _httpContextAccessor.HttpContext?.Items[HeaderKey]?.ToString();

        if (!string.IsNullOrWhiteSpace(correlationId) && !request.Headers.Contains(HeaderKey))
        {
            request.Headers.Add(HeaderKey, correlationId);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
