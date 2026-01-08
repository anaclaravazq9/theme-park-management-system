using IServicios;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorFechaHoraActualTests
{
    private Mock<IServicioFechaHora> _mockServicioFechaHora = null;
    private ControladorFechaHoraActual _controlador = null;
    private readonly DateTime _fechaHoraActual = new DateTime(2025, 10, 4, 14, 30, 0);

    [TestInitialize]
    public void Setup()
    {
        _mockServicioFechaHora = new Mock<IServicioFechaHora>(MockBehavior.Strict);
        _controlador = new ControladorFechaHoraActual(_mockServicioFechaHora.Object);
    }

    [TestMethod]
    public void Constructor_InicializaControlador()
    {
        Assert.IsNotNull(_controlador);
    }

    [TestMethod]
    public void ObtenerFechaHoraActual_DevuelveOkConFechaCorrecta()
    {
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaHoraActual);

        var resultado = _controlador.ObtenerFechaHoraActual().Result as OkObjectResult;
        var respuesta = resultado.Value as FechaHoraResponse;

        _mockServicioFechaHora.VerifyAll();
        Assert.AreEqual(200, resultado.StatusCode);
        Assert.AreEqual(_fechaHoraActual, respuesta.FechaHora);
    }

    [TestMethod]
    public void ConfigurarFechaHoraActual_DevuelveOkYNuevaFecha()
    {
        var request = new FechaHoraRequest
        {
            FechaHora = "2025-10-04T14:30:00"
        };

        var fechaEsperada = DateTime.Parse(request.FechaHora);
        _mockServicioFechaHora.Setup(s => s.ConfigurarFechaHora(request.FechaHora))
            .Returns(fechaEsperada);

        var resultado = _controlador.ConfigurarFechaHoraActual(request) as OkObjectResult;
        var respuesta = resultado!.Value as FechaHoraResponse;

        _mockServicioFechaHora.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(200, resultado.StatusCode);
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(fechaEsperada.Date, respuesta.FechaHora.Date);
        Assert.AreEqual(fechaEsperada.Hour, respuesta.FechaHora.Hour);
        Assert.AreEqual(fechaEsperada.Minute, respuesta.FechaHora.Minute);
    }

    [TestMethod]
    public void ConfigurarFechaHoraActual_LlamaServicioConFechaCorrecta()
    {
        var fecha = "2025-10-04T15:00:00";
        var request = new FechaHoraRequest { FechaHora = fecha };
        var fechaEsperada = DateTime.Parse(fecha);

        _mockServicioFechaHora.Setup(s => s.ConfigurarFechaHora(fecha))
            .Returns(fechaEsperada);

        _controlador.ConfigurarFechaHoraActual(request);

        _mockServicioFechaHora.Verify(s => s.ConfigurarFechaHora(fecha), Times.Once);
    }

    [TestMethod]
    public void ObtenerFechaHoraActual_DevuelveFechaYHoraEnResponse()
    {
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaHoraActual);

        var resultado = _controlador.ObtenerFechaHoraActual().Result as OkObjectResult;
        var respuesta = resultado.Value as FechaHoraResponse;

        _mockServicioFechaHora.VerifyAll();
        Assert.AreEqual(_fechaHoraActual.Date, respuesta.FechaHora.Date);
        Assert.AreEqual(_fechaHoraActual.Hour, respuesta.FechaHora.Hour);
        Assert.AreEqual(_fechaHoraActual.Minute, respuesta.FechaHora.Minute);
    }

    [TestMethod]
    public void ConfigurarFechaHoraActual_AsignaYDevuelveFechaCorrectamente()
    {
        var mockServicio = new Mock<IServicioFechaHora>(MockBehavior.Strict);
        var controlador = new ControladorFechaHoraActual(mockServicio.Object);
        var fechaConfigurada = new DateTime(2025, 10, 4, 15, 45, 0);

        mockServicio.Setup(s => s.ConfigurarFechaHora(It.IsAny<string>()))
            .Returns(fechaConfigurada);

        var request = new FechaHoraRequest { FechaHora = fechaConfigurada.ToString("s") };
        var resultado = controlador.ConfigurarFechaHoraActual(request) as OkObjectResult;
        var response = resultado!.Value as FechaHoraResponse;

        var nuevaFecha = fechaConfigurada.AddMinutes(5);
        response!.FechaHora = nuevaFecha;

        Assert.AreEqual(nuevaFecha, response.FechaHora);
        mockServicio.VerifyAll();
    }
}
