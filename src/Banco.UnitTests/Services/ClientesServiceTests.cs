namespace Banco.UnitTests.Services;

public class ClientesServiceTests
{
    private readonly Mock<IClienteRepository> _clienteRepo = new();
    private readonly Mock<ICuentaRepository> _cuentaRepo = new();
    private readonly Mock<IBcraService> _bcra = new();
    private readonly ClientesService _service;

    public ClientesServiceTests()
    {
        _service = new ClientesService(
            _clienteRepo.Object, _cuentaRepo.Object, _bcra.Object,
            new Mock<ILogger<ClientesService>>().Object);
    }

    [Fact]
    public async Task ListarAsync_mapea_las_entidades_a_dto()
    {
        var clientes = new[]
        {
            new Cliente { Id = 1, Nombre = "Juan", Apellido = "Pérez", Cuit = "20123456786" },
            new Cliente { Id = 5, Nombre = "YPF S.A.", Apellido = null, Cuit = "30546689979" }
        };
        _clienteRepo.Setup(r => r.ListarAsync()).ReturnsAsync(clientes);

        var resultado = (await _service.ListarAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Equal("Juan", resultado[0].Nombre);
        Assert.Equal("Pérez", resultado[0].Apellido);
        Assert.Equal("20123456786", resultado[0].Cuit);
        Assert.Null(resultado[1].Apellido);   // persona jurídica: sin apellido
    }

    [Fact]
    public async Task ObtenerPorCuitAsync_existente_arma_el_detalle_con_cuentas_y_bcra()
    {
        const string cuit = "20123456786";
        _clienteRepo.Setup(r => r.ObtenerPorCuitAsync(cuit))
            .ReturnsAsync(new Cliente { Id = 1, Nombre = "Juan", Apellido = "Pérez", Cuit = cuit });
        _cuentaRepo.Setup(r => r.ListarPorClienteAsync(1))
            .ReturnsAsync(new[] { new Cuenta { Id = 10, Numero = "001", CodSucursal = "0800", Saldo = 1500.50m } });
        _bcra.Setup(b => b.ObtenerSituacionAsync(cuit))
            .ReturnsAsync(new SituacionBcraDto { Cuit = cuit, Disponible = true, TieneRegistros = false });

        var detalle = await _service.ObtenerPorCuitAsync(cuit);

        Assert.Equal(1, detalle.Id);
        Assert.Equal(cuit, detalle.Cuit);
        Assert.Single(detalle.Cuentas);
        Assert.Equal(1500.50m, detalle.Cuentas[0].Saldo);
        Assert.NotNull(detalle.SituacionBcra);
        Assert.True(detalle.SituacionBcra!.Disponible);
    }

    [Fact]
    public async Task ObtenerPorCuitAsync_inexistente_lanza_excepcion_y_no_consulta_cuentas_ni_bcra()
    {
        const string cuit = "99999999999";
        _clienteRepo.Setup(r => r.ObtenerPorCuitAsync(cuit)).ReturnsAsync((Cliente?)null);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(
            () => _service.ObtenerPorCuitAsync(cuit));

        _cuentaRepo.Verify(r => r.ListarPorClienteAsync(It.IsAny<int>()), Times.Never);
        _bcra.Verify(b => b.ObtenerSituacionAsync(It.IsAny<string>()), Times.Never);
    }
}
