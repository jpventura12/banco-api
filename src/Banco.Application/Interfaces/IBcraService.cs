using Banco.Application.Models;

namespace Banco.Application.Interfaces;

/// <summary>
/// Consulta la situación crediticia de un CUIT en la Central de Deudores del BCRA.
/// Implementación (HttpClient tipado + Polly + cache) en Infrastructure (Etapa 6).
/// </summary>
public interface IBcraService
{
    Task<SituacionBcraDto> ObtenerSituacionAsync(string cuit);
}
