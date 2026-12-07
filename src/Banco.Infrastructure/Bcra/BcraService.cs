using System.Net;
using Banco.Application.Configurations;
using Banco.Application.Interfaces;
using Banco.Application.Models;
using Banco.Infrastructure.Bcra.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Banco.Infrastructure.Bcra;

/// <summary>
/// Consulta la situación crediticia en la Central de Deudores del BCRA.
/// Cachea por CUIT (§6) y, si el BCRA está caído, devuelve una situación
/// degradada (fallback, §11) sin cachear el fallo.
/// </summary>
public class BcraService : IBcraService
{
    private readonly HttpClient _httpClient;
    private readonly ICacheService _cache;
    private readonly CacheOptions _cacheOptions;
    private readonly ILogger<BcraService> _logger;

    public BcraService(
        HttpClient httpClient,
        ICacheService cache,
        IOptions<CacheOptions> cacheOptions,
        ILogger<BcraService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _cacheOptions = cacheOptions.Value;
        _logger = logger;
    }

    public async Task<SituacionBcraDto> ObtenerSituacionAsync(string cuit)
    {
        try
        {
            // Traé del cache "bcra:<cuit>"; si no está, consultá el BCRA; guardalo por N segundos.
            var situacion = await _cache.GetOrCreateAsync(
                $"bcra:{cuit}",
                () => ConsultarSituacionAsync(cuit),
                TimeSpan.FromSeconds(_cacheOptions.BcraExpirationSeconds));

            return situacion ?? SituacionNoDisponible(cuit);
        }
        catch (Exception ex)
        {
            // El BCRA falló (timeout / 5xx tras reintentos / circuito abierto):
            // devolvemos una situación degradada y NO la cacheamos.
            _logger.LogWarning(ex, "BCRA no disponible para CUIT {Cuit}. Se devuelve situación degradada.", cuit);
            return SituacionNoDisponible(cuit);
        }
    }

    private async Task<SituacionBcraDto> ConsultarSituacionAsync(string cuit)
    {
        var url = $"centraldedeudores/v1.0/deudas/{cuit}";
        _logger.LogInformation("BCRA request: GET {Url}", url);

        var response = await _httpClient.GetAsync(url);
        _logger.LogInformation("BCRA response: {StatusCode} para GET {Url}", (int)response.StatusCode, url);

        // 404 = CUIT sin registros. Es un caso normal, no un error.
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return new SituacionBcraDto { Cuit = cuit, Disponible = true, TieneRegistros = false };
        }

        // 5xx u otros: lanza excepción -> la toman Polly (retry/breaker) y, en última instancia, el fallback.
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var bcra = JsonConvert.DeserializeObject<BcraDeudasResponse>(json);

        return Mapear(cuit, bcra);
    }

    private static SituacionBcraDto Mapear(string cuit, BcraDeudasResponse? bcra)
    {
        var dto = new SituacionBcraDto { Cuit = cuit, Disponible = true, TieneRegistros = false };

        var resultados = bcra?.Results;
        if (resultados is null)
            return dto;

        dto.Denominacion = resultados.Denominacion;

        // El BCRA informa por período; tomamos el más reciente.
        var ultimoPeriodo = resultados.Periodos?.LastOrDefault();
        if (ultimoPeriodo?.Entidades is { Count: > 0 } entidades)
        {
            dto.TieneRegistros = true;
            dto.Deudas = entidades
                .Select(e => new DeudaBcraDto
                {
                    Entidad = e.Entidad,
                    Situacion = e.Situacion,
                    Monto = e.Monto
                })
                .ToList();
        }

        return dto;
    }

    private static SituacionBcraDto SituacionNoDisponible(string cuit) =>
        new() { Cuit = cuit, Disponible = false, TieneRegistros = false };
}
