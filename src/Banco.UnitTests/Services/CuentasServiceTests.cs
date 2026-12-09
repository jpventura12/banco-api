namespace Banco.UnitTests.Services;

public class CuentasServiceTests
{
    private readonly Mock<ICuentaRepository> _cuentaRepo = new();
    private readonly Mock<IMovimientoRepository> _movimientoRepo = new();
    private readonly CuentasService _service;

    public CuentasServiceTests()
    {
        _service = new CuentasService(
            _cuentaRepo.Object, _movimientoRepo.Object,
            new Mock<ILogger<CuentasService>>().Object);
    }

    [Fact]
    public async Task ObtenerConMovimientosAsync_existente_arma_el_detalle_con_movimientos()
    {
        _cuentaRepo.Setup(r => r.ObtenerPorIdAsync(6))
            .ReturnsAsync(new Cuenta { Id = 6, IdCliente = 5, Numero = "080000000001", CodSucursal = "0800", Saldo = 53250000m });
        _movimientoRepo.Setup(r => r.ListarPorCuentaAsync(6))
            .ReturnsAsync(new[]
            {
                new Movimiento { Id = 1, Fecha = new DateTime(2025, 1, 10), Tipo = "HABERES", Descripcion = "Sueldo", Importe = 1000m },
                new Movimiento { Id = 2, Fecha = new DateTime(2025, 1, 11), Tipo = "EXTRACCIÓN", Descripcion = null, Importe = -500m }
            });

        var detalle = await _service.ObtenerConMovimientosAsync(6);

        Assert.Equal(6, detalle.Id);
        Assert.Equal(5, detalle.IdCliente);
        Assert.Equal("080000000001", detalle.Numero);
        Assert.Equal(2, detalle.Movimientos.Count);
        Assert.Equal(-500m, detalle.Movimientos[1].Importe);
        Assert.Null(detalle.Movimientos[1].Descripcion);
    }

    [Fact]
    public async Task ObtenerConMovimientosAsync_inexistente_lanza_excepcion_y_no_consulta_movimientos()
    {
        _cuentaRepo.Setup(r => r.ObtenerPorIdAsync(999)).ReturnsAsync((Cuenta?)null);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(
            () => _service.ObtenerConMovimientosAsync(999));

        _movimientoRepo.Verify(r => r.ListarPorCuentaAsync(It.IsAny<int>()), Times.Never);
    }
}
