namespace Banco.Application.Interfaces;

/// <summary>
/// Contexto de la request en curso. Transporta el número de tracking
/// (correlation id) para trazar logs y propagarlo al BCRA.
/// </summary>
public interface IRequestContext
{
    string TrackingNumber { get; set; }
}
