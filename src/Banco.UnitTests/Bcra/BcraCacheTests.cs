using System.Net;
using Banco.Application.Configurations;
using Banco.Infrastructure.Bcra;
using Banco.Infrastructure.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq.Protected;

namespace Banco.UnitTests.Bcra;

public class BcraCacheTests
{
    [Fact]
    public async Task ObtenerSituacionAsync_segundo_request_mismo_cuit_no_vuelve_a_llamar_al_bcra()
    {
        const string cuit = "30546689979";

        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.NotFound));

        var service = CrearBcraService(handler.Object);

        var primera = await service.ObtenerSituacionAsync(cuit);
        var segunda = await service.ObtenerSituacionAsync(cuit);

        // 404 = CUIT sin registros, pero disponible (no es una falla).
        Assert.True(primera.Disponible);
        Assert.False(primera.TieneRegistros);
        Assert.True(segunda.Disponible);

        // Clave de §13.2: el BCRA se llamó UNA sola vez (1ª MISS, 2ª HIT).
        handler.Protected().Verify("SendAsync", Times.Once(),
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>());
    }

    private static BcraService CrearBcraService(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.bcra.gob.ar/") };
        var cache = new MemoryCacheService(
            new MemoryCache(new MemoryCacheOptions()),
            new Mock<ILogger<MemoryCacheService>>().Object);
        var options = Options.Create(new CacheOptions { BcraExpirationSeconds = 300 });

        return new BcraService(httpClient, cache, options, new Mock<ILogger<BcraService>>().Object);
    }
}
