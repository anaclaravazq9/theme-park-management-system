using Dominio;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorIncidenciasTests
{
    private Mock<IGestorAtracciones> _mockGestorAtracciones = null!;
    private ControladorIncidencias _controladorIncidencias = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockGestorAtracciones = new Mock<IGestorAtracciones>();
        _controladorIncidencias = new ControladorIncidencias(_mockGestorAtracciones.Object);
    }

    public CrearIncidenciaRequest CrearRequest()
    {
        var incidencia = new CrearIncidenciaRequest
        {
            Nombre = "IncidenciaTest",
            Descripcion = "Descripción de prueba",
            Fecha = new DateTime(2024, 6, 1)
        };
        return incidencia;
    }

    [TestMethod]
    public void Constructor_InicializaControlador()
    {
        Assert.IsNotNull(_controladorIncidencias);
    }

    [TestMethod]
    public void CrearIncidencia_DevuelveIncidenciaNoNula()
    {
        _mockGestorAtracciones.Setup(g => g.AgregarIncidencia(It.IsAny<Incidencia>(), It.IsAny<int>()))
            .Returns<Incidencia, int>((incidencia, _) => incidencia);

        var request = CrearRequest();
        var resultado = _controladorIncidencias.CrearIncidencia(1, request);
        var createdResult = resultado.Result as CreatedResult;

        Assert.IsNotNull(createdResult);
        Assert.IsNotNull(createdResult.Value);
    }

    [TestMethod]
    public void CrearIncidencia_LlamaAgregarIncidenciaEnGestor()
    {
        _mockGestorAtracciones.Setup(g => g.AgregarIncidencia(It.IsAny<Incidencia>(), It.IsAny<int>()))
            .Returns<Incidencia, int>((incidencia, _) => incidencia);

        var request = CrearRequest();

        _controladorIncidencias.CrearIncidencia(1, request);

        _mockGestorAtracciones.Verify(
            g => g.AgregarIncidencia(
                It.Is<Incidencia>(i =>
                    i.Nombre == request.Nombre &&
                    i.Descripcion == request.Descripcion &&
                    i.Fecha == request.Fecha), 1),
            Times.Once);
    }

    [TestMethod]
    public void CrearIncidencia_DevuelveIdCorrecto()
    {
        var request = CrearRequest();
        var expectedId = 42;

        var incidencia = request.AEntidad();
        incidencia.Id = expectedId;

        _mockGestorAtracciones
            .Setup(g => g.AgregarIncidencia(It.IsAny<Incidencia>(), 1))
            .Returns<Incidencia, int>((incidencia, _) => incidencia)
            .Callback<Incidencia, int>((i, _) => i.Id = expectedId);

        var resultado = _controladorIncidencias.CrearIncidencia(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearIncidenciaResponse;

        Assert.AreEqual(expectedId, response.Id);
    }

    [TestMethod]
    public void CrearIncidencia_DevuelveNombreCorrecto()
    {
        _mockGestorAtracciones.Setup(g => g.AgregarIncidencia(It.IsAny<Incidencia>(), It.IsAny<int>()))
            .Returns<Incidencia, int>((incidencia, _) => incidencia);

        var request = CrearRequest();

        var resultado = _controladorIncidencias.CrearIncidencia(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearIncidenciaResponse;

        Assert.AreEqual(request.Nombre, response.Nombre);
    }

    [TestMethod]
    public void CrearIncidencia_DevuelveDescripcionCorrecta()
    {
        _mockGestorAtracciones.Setup(g => g.AgregarIncidencia(It.IsAny<Incidencia>(), It.IsAny<int>()))
            .Returns<Incidencia, int>((incidencia, _) => incidencia);

        var request = CrearRequest();

        var resultado = _controladorIncidencias.CrearIncidencia(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearIncidenciaResponse;

        Assert.AreEqual(request.Descripcion, response.Descripcion);
    }

    [TestMethod]
    public void CrearIncidencia_DevuelveFechaCorrecta()
    {
        _mockGestorAtracciones.Setup(g => g.AgregarIncidencia(It.IsAny<Incidencia>(), It.IsAny<int>()))
            .Returns<Incidencia, int>((incidencia, _) => incidencia);

        var request = CrearRequest();

        var resultado = _controladorIncidencias.CrearIncidencia(1, request);
        var createdResult = resultado.Result as CreatedResult;
        var response = createdResult.Value as CrearIncidenciaResponse;

        Assert.AreEqual(request.Fecha, response.Fecha);
    }

    [TestMethod]
    public void EliminarIncidencia_LlamaEliminarIncidenciaEnGestor()
    {
        _controladorIncidencias.EliminarIncidencia(5);

        _mockGestorAtracciones.Verify(g => g.EliminarIncidencia(5), Times.Once);
    }

    [TestMethod]
    public void EliminarIncidencia_DevuelveNoContent()
    {
        var resultado = _controladorIncidencias.EliminarIncidencia(5);

        Assert.IsInstanceOfType(resultado, typeof(NoContentResult));
    }
}
