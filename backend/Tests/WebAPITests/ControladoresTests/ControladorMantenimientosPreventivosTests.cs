using Dominio;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorMantenimientosPreventivosTests
{
    private Mock<IGestorAtracciones> _mockGestorAtracciones = null!;
    private ControladorMantenimientosPreventivos _controlador = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockGestorAtracciones = new Mock<IGestorAtracciones>();
        _controlador = new ControladorMantenimientosPreventivos(_mockGestorAtracciones.Object);
    }

    private CrearMantenimientoPreventivoRequest CrearRequest()
    {
        return new CrearMantenimientoPreventivoRequest
        {
            FechaInicio = new DateTime(2024, 6, 1),
            Duracion = 5,
            Descripcion = "Mantenimiento test"
        };
    }

    [TestMethod]
    public void Constructor_InicializaControlador()
    {
        Assert.IsNotNull(_controlador);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_LlamaGestorConParametrosCorrectos()
    {
        var request = CrearRequest();
        var mantenimiento = request.AEntidad();

        _mockGestorAtracciones
            .Setup(g => g.CrearMantenimientoPreventivo(It.IsAny<MantenimientoPreventivo>(), 1))
            .Returns(mantenimiento);

        _controlador.CrearMantenimientoPreventivo(1, request);

        _mockGestorAtracciones.Verify(
            g => g.CrearMantenimientoPreventivo(
                It.Is<MantenimientoPreventivo>(m =>
                    m.FechaInicio == request.FechaInicio &&
                    m.Duracion == request.Duracion &&
                    m.Descripcion == request.Descripcion),
                1),
            Times.Once);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_DevuelveIdCorrecto()
    {
        var request = CrearRequest();
        var expectedId = 42;
        var mantenimiento = request.AEntidad();
        mantenimiento.Id = expectedId;

        _mockGestorAtracciones
            .Setup(g => g.CrearMantenimientoPreventivo(It.IsAny<MantenimientoPreventivo>(), 1))
            .Returns(mantenimiento);

        var resultado = _controlador.CrearMantenimientoPreventivo(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearMantenimientoPreventivoResponse;

        Assert.AreEqual(expectedId, response.Id);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_DevuelveFechaInicioCorrecta()
    {
        var request = CrearRequest();
        var mantenimiento = request.AEntidad();

        _mockGestorAtracciones
            .Setup(g => g.CrearMantenimientoPreventivo(It.IsAny<MantenimientoPreventivo>(), 1))
            .Returns(mantenimiento);

        var resultado = _controlador.CrearMantenimientoPreventivo(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearMantenimientoPreventivoResponse;

        Assert.AreEqual(request.FechaInicio, response.FechaInicio);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_DevuelveDuracionCorrecta()
    {
        var request = CrearRequest();
        var mantenimiento = request.AEntidad();

        _mockGestorAtracciones
            .Setup(g => g.CrearMantenimientoPreventivo(It.IsAny<MantenimientoPreventivo>(), 1))
            .Returns(mantenimiento);

        var resultado = _controlador.CrearMantenimientoPreventivo(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearMantenimientoPreventivoResponse;

        Assert.AreEqual(request.Duracion, response.Duracion);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_DevuelveDescripcionCorrecta()
    {
        var request = CrearRequest();
        var mantenimiento = request.AEntidad();

        _mockGestorAtracciones
            .Setup(g => g.CrearMantenimientoPreventivo(It.IsAny<MantenimientoPreventivo>(), 1))
            .Returns(mantenimiento);

        var resultado = _controlador.CrearMantenimientoPreventivo(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearMantenimientoPreventivoResponse;

        Assert.AreEqual(request.Descripcion, response.Descripcion);
    }
}
