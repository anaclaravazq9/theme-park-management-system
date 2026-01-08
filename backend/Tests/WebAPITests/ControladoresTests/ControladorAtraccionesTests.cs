using Dominio;
using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorAtraccionesTests
{
    private Mock<IGestorAtracciones> _gestorAtracciones = null!;
    private ControladorAtracciones _controladorAtracciones = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _gestorAtracciones = new Mock<IGestorAtracciones>();
        _controladorAtracciones = new ControladorAtracciones(_gestorAtracciones.Object);
    }

    private ObtenerAtraccionesResponse GetObtenerAtraccionesResponse(Atraccion atraccion)
    {
        var atracciones = new List<Atraccion> { atraccion };
        _gestorAtracciones.Setup(g => g.ObtenerAtracciones()).Returns(atracciones);
        var result = _controladorAtracciones.ObtenerAtracciones();
        var okResult = result.Result as OkObjectResult;
        return okResult.Value as ObtenerAtraccionesResponse;
    }

    private Atraccion CrearAtraccionDefault()
    {
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.Espectaculo, 12, 30, "Atracción de alta velocidad");
        atraccion.Id = 123;
        return atraccion;
    }

    private CrearAtraccionRequest CrearAtraccionRequestDefault()
    {
        return new CrearAtraccionRequest
        {
            Nombre = "Montaña Rusa",
            TipoDeAtraccion = "Espectaculo",
            EdadMinima = 12,
            CapacidadMaxima = 30,
            Descripcion = "Atracción de alta velocidad"
        };
    }

    private ModificarAtraccionRequest CrearModificarAtraccionRequestDefault()
    {
        return new ModificarAtraccionRequest
        {
            Nombre = "Montaña Rusa",
            TipoDeAtraccion = TipoDeAtraccion.Espectaculo.ToString(),
            EdadMinima = 12,
            CapacidadMaxima = 30,
            Descripcion = "Atracción de alta velocidad"
        };
    }

    private ModificarAtraccionResponse GetModificarAtraccionResponse(int id, ModificarAtraccionRequest request)
    {
        var atraccion = new Atraccion(request.Nombre, Enum.Parse<TipoDeAtraccion>(request.TipoDeAtraccion), request.EdadMinima, request.CapacidadMaxima, request.Descripcion) { Id = id };
        _gestorAtracciones.Setup(g => g.ModificarAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        var result = _controladorAtracciones.ModificarAtraccion(id, request);
        var okResult = result.Result as OkObjectResult;
        return okResult.Value as ModificarAtraccionResponse;
    }

    [TestMethod]
    public void Constructor_IncializaCorrectamente()
    {
        Assert.IsNotNull(_controladorAtracciones);
    }

    [TestMethod]
    public void CrearAtraccion_LlamaAGestor()
    {
        var request = CrearAtraccionRequestDefault();

        var atraccion = CrearAtraccionDefault();
        _gestorAtracciones.Setup(g => g.CrearAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        _controladorAtracciones.CrearAtraccion(request);

        _gestorAtracciones.Verify(g => g.CrearAtraccion(It.Is<Atraccion>(
            a => a.Nombre == "Montaña Rusa" &&
                 a.TipoDeAtraccion == TipoDeAtraccion.Espectaculo &&
                 a.EdadMinima == 12 &&
                 a.CapacidadMaxima == 30 &&
                 a.Descripcion == "Atracción de alta velocidad")), Times.Once);
    }

    [TestMethod]
    public void CrearAtraccion_ResponseNombreCoincideConRequest()
    {
        var request = CrearAtraccionRequestDefault();

        var atraccion = new Atraccion(request.Nombre, Enum.Parse<TipoDeAtraccion>(request.TipoDeAtraccion, true), request.EdadMinima, request.CapacidadMaxima, request.Descripcion);
        _gestorAtracciones.Setup(g => g.CrearAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        var result = _controladorAtracciones.CrearAtraccion(request);
        var createdResult = result.Result as CreatedResult;
        var response = createdResult.Value as CrearAtraccionResponse;

        Assert.AreEqual(request.Nombre, response.Nombre);
    }

    [TestMethod]
    public void CrearAtraccion_ResponseIdCoincideConAtraccion()
    {
        var request = CrearAtraccionRequestDefault();

        var atraccion = new Atraccion(request.Nombre, Enum.Parse<TipoDeAtraccion>(request.TipoDeAtraccion, true), request.EdadMinima, request.CapacidadMaxima, request.Descripcion);
        atraccion.Id = 123;
        _gestorAtracciones.Setup(g => g.CrearAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        var result = _controladorAtracciones.CrearAtraccion(request);
        var createdResult = result.Result as CreatedResult;
        var response = createdResult.Value as CrearAtraccionResponse;

        Assert.AreEqual(atraccion.Id, response.Id);
    }

    [TestMethod]
    public void CrearAtraccion_ResponseTipoDeAtraccionCoincideConRequest()
    {
        var request = CrearAtraccionRequestDefault();

        var atraccion = new Atraccion(request.Nombre, Enum.Parse<TipoDeAtraccion>(request.TipoDeAtraccion, true), request.EdadMinima, request.CapacidadMaxima, request.Descripcion);
        _gestorAtracciones.Setup(g => g.CrearAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        var result = _controladorAtracciones.CrearAtraccion(request);
        var createdResult = result.Result as CreatedResult;
        var response = createdResult.Value as CrearAtraccionResponse;

        Assert.AreEqual(request.TipoDeAtraccion, response.TipoDeAtraccion);
    }

    [TestMethod]
    public void CrearAtraccion_ResponseEdadMinimaCoincideConRequest()
    {
        var request = CrearAtraccionRequestDefault();

        var atraccion = new Atraccion(request.Nombre, Enum.Parse<TipoDeAtraccion>(request.TipoDeAtraccion, true), request.EdadMinima, request.CapacidadMaxima, request.Descripcion);
        _gestorAtracciones.Setup(g => g.CrearAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        var result = _controladorAtracciones.CrearAtraccion(request);
        var createdResult = result.Result as CreatedResult;
        var response = createdResult.Value as CrearAtraccionResponse;

        Assert.AreEqual(request.EdadMinima, response.EdadMinima);
    }

    [TestMethod]
    public void CrearAtraccion_ResponseCapacidadMaximaCoincideConRequest()
    {
        var request = CrearAtraccionRequestDefault();

        var atraccion = new Atraccion(request.Nombre, Enum.Parse<TipoDeAtraccion>(request.TipoDeAtraccion, true), request.EdadMinima, request.CapacidadMaxima, request.Descripcion);
        _gestorAtracciones.Setup(g => g.CrearAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        var result = _controladorAtracciones.CrearAtraccion(request);
        var createdResult = result.Result as CreatedResult;
        var response = createdResult.Value as CrearAtraccionResponse;

        Assert.AreEqual(request.CapacidadMaxima, response.CapacidadMaxima);
    }

    [TestMethod]
    public void CrearAtraccion_ResponseDescripcionCoincideConRequest()
    {
        var request = CrearAtraccionRequestDefault();

        var atraccion = new Atraccion(request.Nombre, Enum.Parse<TipoDeAtraccion>(request.TipoDeAtraccion, true), request.EdadMinima, request.CapacidadMaxima, request.Descripcion);
        _gestorAtracciones.Setup(g => g.CrearAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        var result = _controladorAtracciones.CrearAtraccion(request);
        var createdResult = result.Result as CreatedResult;
        var response = createdResult.Value as CrearAtraccionResponse;

        Assert.AreEqual(request.Descripcion, response.Descripcion);
    }

    [TestMethod]
    public void EliminarAtraccion_DevuelveNoContent()
    {
        var result = _controladorAtracciones.EliminarAtraccion(1);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public void EliminarAtraccion_LlamaAGestor()
    {
        _controladorAtracciones.EliminarAtraccion(1);

        _gestorAtracciones.Verify(g => g.EliminarAtraccion(1), Times.Once);
    }

    [TestMethod]
    public void ModificarAtraccion_LlamaAGestorConEntidadCorrecta()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var id = 123;
        var atraccion = new Atraccion(request.Nombre, TipoDeAtraccion.Espectaculo, request.EdadMinima, request.CapacidadMaxima, request.Descripcion) { Id = id };
        _gestorAtracciones.Setup(g => g.ModificarAtraccion(It.IsAny<Atraccion>())).Returns(atraccion);

        _controladorAtracciones.ModificarAtraccion(id, request);

        _gestorAtracciones.Verify(g => g.ModificarAtraccion(It.Is<Atraccion>(
            a => a.Id == id &&
                 a.Nombre == request.Nombre &&
                 a.EdadMinima == request.EdadMinima &&
                 a.CapacidadMaxima == request.CapacidadMaxima &&
                 a.Descripcion == request.Descripcion)), Times.Once);
    }

    [TestMethod]
    public void ObtenerAforoAtraccion_LlamaAGestor()
    {
        _gestorAtracciones.Setup(g => g.ConsultarAforo(It.IsAny<int>())).Returns((5, 10));

        _controladorAtracciones.ObtenerAforoAtraccion(1);

        _gestorAtracciones.Verify(g => g.ConsultarAforo(1), Times.Once);
    }

    [TestMethod]
    public void ObtenerAforoAtraccion_ResponseValoresCorrectos()
    {
        _gestorAtracciones.Setup(g => g.ConsultarAforo(It.IsAny<int>())).Returns((7, 3));

        var result = _controladorAtracciones.ObtenerAforoAtraccion(1);
        var okResult = result.Result as OkObjectResult;
        var response = okResult.Value as AforoAtraccionResponse;

        Assert.AreEqual(7, response.Ocupados);
        Assert.AreEqual(3, response.Libres);
    }

    [TestMethod]
    public void ObtenerAtracciones_LlamaAGestor()
    {
        var atracciones = new List<Atraccion>();
        _gestorAtracciones.Setup(g => g.ObtenerAtracciones()).Returns(atracciones);

        _controladorAtracciones.ObtenerAtracciones();

        _gestorAtracciones.Verify(g => g.ObtenerAtracciones(), Times.Once);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseContieneAtracciones()
    {
        var atraccion = CrearAtraccionDefault();

        var atracciones = new List<Atraccion> { atraccion };
        _gestorAtracciones.Setup(g => g.ObtenerAtracciones()).Returns(atracciones);

        var result = _controladorAtracciones.ObtenerAtracciones();
        var okResult = result.Result as OkObjectResult;
        var response = okResult.Value as ObtenerAtraccionesResponse;

        Assert.AreEqual(atracciones.Count, response.Atracciones.Count);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseIdCoincideConAtraccion()
    {
        var atraccion = CrearAtraccionDefault();
        var response = GetObtenerAtraccionesResponse(atraccion);
        Assert.AreEqual(atraccion.Id, response.Atracciones[0].Id);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseNombreCoincideConAtraccion()
    {
        var atraccion = CrearAtraccionDefault();
        var response = GetObtenerAtraccionesResponse(atraccion);
        Assert.AreEqual(atraccion.Nombre, response.Atracciones[0].Nombre);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseTipoDeAtraccionCoincideConAtraccion()
    {
        var atraccion = CrearAtraccionDefault();
        var response = GetObtenerAtraccionesResponse(atraccion);
        Assert.AreEqual(atraccion.TipoDeAtraccion.ToString(), response.Atracciones[0].TipoDeAtraccion);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseEdadMinimaCoincideConAtraccion()
    {
        var atraccion = CrearAtraccionDefault();
        var response = GetObtenerAtraccionesResponse(atraccion);
        Assert.AreEqual(atraccion.EdadMinima, response.Atracciones[0].EdadMinima);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseCapacidadMaximaCoincideConAtraccion()
    {
        var atraccion = CrearAtraccionDefault();
        var response = GetObtenerAtraccionesResponse(atraccion);
        Assert.AreEqual(atraccion.CapacidadMaxima, response.Atracciones[0].CapacidadMaxima);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseDescripcionCoincideConAtraccion()
    {
        var atraccion = CrearAtraccionDefault();
        var response = GetObtenerAtraccionesResponse(atraccion);
        Assert.AreEqual(atraccion.Descripcion, response.Atracciones[0].Descripcion);
    }

    [TestMethod]
    public void ObtenerAtracciones_IncidenciaActivaDevuelveIncidenciaCorrecta()
    {
        var fechaIncidencia = DateTime.Today.AddDays(-1);
        var incidencia = new Incidencia("Falla técnica", "decripción de la falla", fechaIncidencia, null) { Id = 1 };
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.Espectaculo, 12, 30, "Atracción de alta velocidad") { Id = 123 };
        atraccion.AgregarIncidenciaActiva(incidencia);
        var atracciones = new List<Atraccion> { atraccion };
        _gestorAtracciones.Setup(g => g.ObtenerAtracciones()).Returns(atracciones);

        var result = _controladorAtracciones.ObtenerAtracciones();
        var okResult = result.Result as OkObjectResult;
        var response = okResult.Value as ObtenerAtraccionesResponse;
        var incidenciaResponse = response.Atracciones[0].IncidenciasActivas[0];

        Assert.IsNotNull(incidenciaResponse);
        Assert.AreEqual(incidencia.Id, incidenciaResponse.Id);
        Assert.AreEqual(incidencia.Nombre, incidenciaResponse.Nombre);
        Assert.AreEqual(incidencia.Descripcion, incidenciaResponse.Descripcion);
        Assert.AreEqual(incidencia.Fecha, incidenciaResponse.Fecha);
        Assert.AreEqual(incidencia.FechaFin, incidenciaResponse.FechaFin);
    }

    [TestMethod]
    public void ObtenerAtracciones_ResponseCapacidadLibreCoincideConAtraccion()
    {
        var atraccion = CrearAtraccionDefault();
        var response = GetObtenerAtraccionesResponse(atraccion);
        Assert.AreEqual(atraccion.CapacidadLibre, response.Atracciones[0].CapacidadLibre);
    }

    [TestMethod]
    public void ModificarAtraccion_ResponseIdCoincideConId()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var id = 123;
        var response = GetModificarAtraccionResponse(id, request);
        Assert.AreEqual(id, response.Id);
    }

    [TestMethod]
    public void ModificarAtraccion_ResponseNombreCoincideConRequest()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var id = 123;
        var response = GetModificarAtraccionResponse(id, request);
        Assert.AreEqual(request.Nombre, response.Nombre);
    }

    [TestMethod]
    public void ModificarAtraccion_ResponseTipoDeAtraccionCoincideConRequest()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var id = 123;
        var response = GetModificarAtraccionResponse(id, request);
        Assert.AreEqual(request.TipoDeAtraccion, response.TipoDeAtraccion);
    }

    [TestMethod]
    public void ModificarAtraccion_ResponseEdadMinimaCoincideConRequest()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var id = 123;
        var response = GetModificarAtraccionResponse(id, request);
        Assert.AreEqual(request.EdadMinima, response.EdadMinima);
    }

    [TestMethod]
    public void ModificarAtraccion_ResponseCapacidadMaximaCoincideConRequest()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var id = 123;
        var response = GetModificarAtraccionResponse(id, request);
        Assert.AreEqual(request.CapacidadMaxima, response.CapacidadMaxima);
    }

    [TestMethod]
    public void ModificarAtraccion_ResponseDescripcionCoincideConRequest()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var id = 123;
        var response = GetModificarAtraccionResponse(id, request);
        Assert.AreEqual(request.Descripcion, response.Descripcion);
    }

    [TestMethod]
    public void ModificarAtraccion_ResponseCapacidadLibreCoincideConRequest()
    {
        var request = CrearModificarAtraccionRequestDefault();
        var atraccion = request.AEntidad();
        var id = 123;
        var response = GetModificarAtraccionResponse(id, request);
        Assert.AreEqual(atraccion.CapacidadLibre, response.CapacidadLibre);
    }
}
