using Banco.Application.Interfaces;

namespace Banco.Application.Services;

/// <summary>
/// Implementación scoped de IRequestContext: guarda el número de tracking
/// (correlation id) de la request en curso. Lo setea el controller al entrar.
/// </summary>
public class RequestContext : IRequestContext
{
    public string TrackingNumber { get; set; } = string.Empty;
}
