using System.Net;
using Banco.Infrastructure.Bcra;
using Banco.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq.Protected;
using Polly.CircuitBreaker;

namespace Banco.UnitTests.Bcra;

public class BcraResilienceTests
{
    [Fact]
    public async Task Retry_reintenta_los_fallos_transitorios_y_termina_con_exito()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .SetupSequence<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable))
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable))
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") });

        var provider = BuildProvider(handler.Object, retryCount: 2, cbFailures: 5);
        var bcra = provider.GetRequiredService<IBcraService>();

        var resultado = await bcra.ObtenerSituacionAsync("30546689979");

        // Tras 2 reintentos, el 3er intento (200) funcionó.
        Assert.True(resultado.Disponible);
        handler.Protected().Verify("SendAsync", Times.Exactly(3),
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task CircuitBreaker_abre_el_circuito_tras_fallos_repetidos()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var provider = BuildProvider(handler.Object, retryCount: 2, cbFailures: 2);
        var bcra = provider.GetRequiredService<IBcraService>();
        var breaker = provider.GetRequiredService<ICircuitBreakerPolicy>();

        var resultado = await bcra.ObtenerSituacionAsync("30546689979");

        Assert.False(resultado.Disponible);                      // fallback, no lanza excepción
        Assert.Equal(CircuitState.Open, breaker.CircuitState);   // §11: el circuito quedó abierto
    }

    [Fact]
    public async Task Fallback_ante_fallo_del_bcra_devuelve_situacion_no_disponible_sin_lanzar()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("BCRA caído"));

        var provider = BuildProvider(handler.Object, retryCount: 1, cbFailures: 5);
        var bcra = provider.GetRequiredService<IBcraService>();

        var resultado = await bcra.ObtenerSituacionAsync("30546689979");

        Assert.False(resultado.Disponible);
        Assert.False(resultado.TieneRegistros);
        Assert.Equal("30546689979", resultado.Cuit);
    }

    private static ServiceProvider BuildProvider(HttpMessageHandler handler, int retryCount, int cbFailures)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Bcra:BaseAddress"] = "https://api.bcra.gob.ar/",
                ["Bcra:TimeoutSeconds"] = "5",
                ["Bcra:RetryCount"] = retryCount.ToString(),
                ["Bcra:CircuitBreakerFailures"] = cbFailures.ToString(),
                ["Bcra:CircuitBreakerDurationSeconds"] = "30",
                ["Cache:BcraExpirationSeconds"] = "300",
                ["Database:ConnectionString"] = "Data Source=:memory:"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddInfrastructure(config);

        // Reemplaza SOLO el handler HTTP por el mock; las políticas de Polly
        // (retry/circuit breaker/timeout) registradas por AddInfrastructure quedan.
        services.AddHttpClient<IBcraService, BcraService>()
            .ConfigurePrimaryHttpMessageHandler(() => handler);

        return services.BuildServiceProvider();
    }
}
