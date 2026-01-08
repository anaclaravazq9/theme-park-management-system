using Dominio.Puntuaciones;
using IServicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorEstrategiasTests
{
    private ControladorEstrategias? _controladorEstrategias;

    [TestMethod]
    public void Constructor_InicializaControlador()
    {
        var mockServicio = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        _controladorEstrategias = new ControladorEstrategias(mockServicio.Object);
        Assert.IsNotNull(_controladorEstrategias);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_LlamaServicioYDevuelveOkConEstrategia()
    {
        var mockServicio = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        var request = new CambiarEstrategiaActivaRequest { NombreEstrategia = "PuntajePorTiempo" };

        var estrategiaMock = new Mock<EstrategiaPuntuacion>();
        estrategiaMock.SetupGet(e => e.Tipo).Returns(request.NombreEstrategia);

        mockServicio.Setup(s => s.CambiarEstrategiaActiva(request.NombreEstrategia))
            .Returns(estrategiaMock.Object);

        _controladorEstrategias = CrearControladorConServicio(mockServicio);

        var resultado = _controladorEstrategias.CambiarEstrategiaActiva(request);
        var okResult = resultado.Result as OkObjectResult;
        var respuesta = okResult?.Value as EstrategiaResponse;

        mockServicio.VerifyAll();
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(request.NombreEstrategia, respuesta!.Estrategia);
    }

    [TestMethod]
    public void ObtenerEstrategias_DevuelveListaDeEstrategias()
    {
        var mockServicio = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        var estrategias = new List<string> { "PorTiempo", "PorPuntosExtra" };
        mockServicio.Setup(s => s.ObtenerEstrategiasDisponibles(false)).Returns(estrategias);

        _controladorEstrategias = CrearControladorConServicio(mockServicio);

        var resultado = _controladorEstrategias.ObtenerEstrategias(false).Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerEstrategiasResponse;

        mockServicio.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(2, respuesta!.Estrategias.Count);
        Assert.AreEqual("PorTiempo", respuesta.Estrategias[0]);
    }

    [TestMethod]
    public void ObtenerEstrategias_SinEstrategias_DevuelveListaVacia()
    {
        var mockServicio = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        mockServicio.Setup(s => s.ObtenerEstrategiasDisponibles(true)).Returns([]);

        _controladorEstrategias = CrearControladorConServicio(mockServicio);

        var resultado = _controladorEstrategias.ObtenerEstrategias(true).Result as OkObjectResult;
        var respuesta = resultado.Value as ObtenerEstrategiasResponse;

        mockServicio.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(0, respuesta.Estrategias.Count);
    }

    private ControladorEstrategias CrearControladorConServicio(Mock<IServicioPuntuacion> mockServicio)
    {
        var controlador = new ControladorEstrategias(mockServicio.Object);
        controlador.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controlador;
    }
}
