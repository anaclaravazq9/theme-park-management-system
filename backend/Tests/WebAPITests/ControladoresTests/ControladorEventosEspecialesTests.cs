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
public class ControladorEventosEspecialesTests
{
    private Mock<IGestorEventosEspeciales> _gestorEventosEspeciales = null!;
    private ControladorEventosEspeciales _controlador = null!;

    [TestInitialize]
    public void Setup()
    {
        _gestorEventosEspeciales = new Mock<IGestorEventosEspeciales>();
        _controlador = new ControladorEventosEspeciales(_gestorEventosEspeciales.Object);
    }

    private CrearEventoEspecialRequest CrearRequest()
    {
        return new CrearEventoEspecialRequest
        {
            Nombre = "Fiesta",
            FechaInicio = new DateTime(2030, 1, 1, 10, 0, 0),
            Aforo = 100,
            CostoAdicional = 50,
            AtraccionesIncluidas = [1, 2]
        };
    }

    private CrearEventoEspecialResponse EjecutarYObtenerResponse()
    {
        var request = CrearRequest();
        var result = _controlador.CrearEventoEspecial(request).Result as CreatedResult;
        return result?.Value as CrearEventoEspecialResponse;
    }

    private EventoEspecial CrearEventoConAtraccionEIncidenciaNoFinalizado(DateTime fechaIncidencia)
    {
        var incidencia = new Incidencia("Incidencia1", "Descripción", fechaIncidencia, null) { Id = 10 };
        var atraccion = new Atraccion("Atraccion1", TipoDeAtraccion.Espectaculo, 5, 20, "AtraccionDesc") { Id = 5 };
        atraccion.AgregarIncidenciaActiva(incidencia);
        var evento = new EventoEspecial("Evento1", new DateTime(2030, 1, 1, 10, 0, 0), 100, 50) { Id = 1 };
        evento.AgregarAtraccionesIncluidas([atraccion]);
        return evento;
    }

    [TestMethod]
    public void Constructor_InicializaCorrectamente()
    {
        Assert.IsNotNull(_controlador);
    }

    [TestMethod]
    public void CrearEventoEspecial_LlamaGestor()
    {
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e);

        var request = new CrearEventoEspecialRequest
        {
            Nombre = "Fiesta",
            FechaInicio = DateTime.Today.AddYears(2),
            Aforo = 100,
            CostoAdicional = 50,
            AtraccionesIncluidas = [1, 2]
        };

        _controlador.CrearEventoEspecial(request);

        _gestorEventosEspeciales.Verify(
            g => g.CrearEventoEspecial(
                It.Is<EventoEspecial>(e =>
                    e.Nombre == request.Nombre &&
                    e.FechaYHoraInicio == request.FechaInicio &&
                    e.Aforo == request.Aforo &&
                    e.CostoAdicional == request.CostoAdicional),
                request.AtraccionesIncluidas),
            Times.Once);
    }

    [TestMethod]
    public void CrearEventoEspecial_DevuelveRespuestaNoNula()
    {
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e);

        var request = new CrearEventoEspecialRequest
        {
            Nombre = "Fiesta",
            FechaInicio = DateTime.Today.AddYears(2),
            Aforo = 100,
            CostoAdicional = 50,
            AtraccionesIncluidas = [1, 2]
        };

        var result = _controlador.CrearEventoEspecial(request).Result as CreatedResult;
        var response = result?.Value as CrearEventoEspecialResponse;

        Assert.IsNotNull(response);
    }

    [TestMethod]
    public void CrearEventoEspecial_ResponseIdCorrecto()
    {
        var request = CrearRequest();

        var idEsperado = 123;
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e)
            .Callback<EventoEspecial, List<int>>((evento, ids) =>
            {
                evento.Id = idEsperado;
            });

        var result = _controlador.CrearEventoEspecial(request).Result as CreatedResult;
        var response = result?.Value as CrearEventoEspecialResponse;

        Assert.IsNotNull(response);
        Assert.AreEqual(idEsperado, response.Id);
    }

    [TestMethod]
    public void CrearEventoEspecial_ResponseNombreCorrecto()
    {
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e);
        var response = EjecutarYObtenerResponse();
        Assert.AreEqual("Fiesta", response.Nombre);
    }

    [TestMethod]
    public void CrearEventoEspecial_ResponseFechaInicioCorrecta()
    {
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e);
        var response = EjecutarYObtenerResponse();
        Assert.AreEqual(new DateTime(2030, 1, 1, 10, 0, 0), response.FechaInicio); // +4h por defecto
    }

    [TestMethod]
    public void CrearEventoEspecial_ResponseFechaFinCorrecta()
    {
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e);
        var response = EjecutarYObtenerResponse();
        Assert.AreEqual(new DateTime(2030, 1, 1, 14, 0, 0), response.FechaFin); // +4h por defecto
    }

    [TestMethod]
    public void CrearEventoEspecial_ResponseAforoCorrecto()
    {
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e);
        var response = EjecutarYObtenerResponse();
        Assert.AreEqual(100, response.Aforo);
    }

    [TestMethod]
    public void CrearEventoEspecial_ResponseCostoAdicionalCorrecto()
    {
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e);
        var response = EjecutarYObtenerResponse();
        Assert.AreEqual(50, response.CostoAdicional);
    }

    [TestMethod]
    public void CrearEventoEspecial_ResponseAtraccionesIncluidasCorrectas()
    {
        var request = CrearRequest();
        var atraccion1 = new Atraccion("nombre1", TipoDeAtraccion.Espectaculo, 10, 10, "descripcion") { Id = 1 };
        var atraccion2 = new Atraccion("nombre2", TipoDeAtraccion.Espectaculo, 10, 10, "descripcion") { Id = 2 };
        var atracciones = new List<Atraccion>
        {
            atraccion1,
            atraccion2
        };
        _gestorEventosEspeciales.Setup(g => g.CrearEventoEspecial(It.IsAny<EventoEspecial>(), It.IsAny<List<int>>()))
            .Returns((EventoEspecial e, List<int> ids) => e)
            .Callback<EventoEspecial, List<int>>((evento, ids) =>
            {
                evento.AtraccionesIncluidas = atracciones;
            });

        var result = _controlador.CrearEventoEspecial(request).Result as CreatedResult;
        var response = result?.Value as CrearEventoEspecialResponse;

        Assert.IsNotNull(response.AtraccionesIncluidas);
        Assert.AreEqual(2, response.AtraccionesIncluidas.Count);

        var atraccion1Response = response.AtraccionesIncluidas[0];
        Assert.AreEqual(1, atraccion1Response.Id);
        Assert.IsNotNull(atraccion1Response.IncidenciasActivas);

        var atraccion2Response = response.AtraccionesIncluidas[1];
        Assert.AreEqual(2, atraccion2Response.Id);
        Assert.IsNotNull(atraccion2Response.IncidenciasActivas);

        foreach(var atraccion in response.AtraccionesIncluidas)
        {
            foreach(var incidencia in atraccion.IncidenciasActivas)
            {
                Assert.IsInstanceOfType(incidencia, typeof(ObtenerIncidenciaResponse));
            }
        }
    }

    [TestMethod]
    public void EliminarEventoEspecial_LlamaGestor()
    {
        var idEvento = 42;
        _controlador.EliminarEventoEspecial(idEvento);

        _gestorEventosEspeciales.Verify(g => g.EliminarEventoEspecial(idEvento), Times.Once);
    }

    [TestMethod]
    public void EliminarEventoEspecial_DevuelveNoContent()
    {
        var resultado = _controlador.EliminarEventoEspecial(5);

        Assert.IsInstanceOfType(resultado, typeof(NoContentResult));
    }

    [TestMethod]
    public void ObtenerEventosNoFinalizados_LlamaGestor()
    {
        _gestorEventosEspeciales.Setup(g => g.ObtenerEventos(true)).Returns([]);

        _controlador.ObtenerEventosNoFinalizados(true);

        _gestorEventosEspeciales.Verify(g => g.ObtenerEventos(true), Times.Once);
    }

    [TestMethod]
    public void ObtenerEventosNoFinalizados_True_DevuelveNoFinalizadosCorrectamente()
    {
        var fechaIncidencia = DateTime.Now.AddHours(-1);
        var evento = CrearEventoConAtraccionEIncidenciaNoFinalizado(fechaIncidencia);
        var eventos = new List<EventoEspecial> { evento };

        _gestorEventosEspeciales.Setup(g => g.ObtenerEventos(true)).Returns(eventos);

        var result = _controlador.ObtenerEventosNoFinalizados(true);
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult, "Expected OkObjectResult");

        var response = okResult.Value as ObtenerEventosEspecialesResponse;
        Assert.IsNotNull(response, "Expected ObtenerEventosEspecialesResponse");

        // validación ObtenerEventosEspecialesResponse
        Assert.AreEqual(1, response.EventosEspeciales.Count);

        var eventoResponse = response.EventosEspeciales[0];
        Assert.AreEqual(1, eventoResponse.Id);
        Assert.AreEqual("Evento1", eventoResponse.Nombre);
        Assert.AreEqual(new DateTime(2030, 1, 1, 10, 0, 0), eventoResponse.FechaInicio);
        Assert.AreEqual(new DateTime(2030, 1, 1, 14, 0, 0), eventoResponse.FechaFin);
        Assert.AreEqual(100, eventoResponse.Aforo);
        Assert.AreEqual(50, eventoResponse.CostoAdicional);
        Assert.AreEqual(100, eventoResponse.CuposDisponibles);

        // validación ObtenerAtraccionesResponse
        var atraccionesResponse = eventoResponse.AtraccionesIncluidas;
        Assert.IsNotNull(atraccionesResponse);
        Assert.AreEqual(1, atraccionesResponse.Count);

        var atraccionResponse = atraccionesResponse[0];
        Assert.AreEqual(5, atraccionResponse.Id);
        Assert.AreEqual("Atraccion1", atraccionResponse.Nombre);
        Assert.AreEqual(TipoDeAtraccion.Espectaculo.ToString(), atraccionResponse.TipoDeAtraccion);
        Assert.AreEqual(5, atraccionResponse.EdadMinima);
        Assert.AreEqual(20, atraccionResponse.CapacidadMaxima);
        Assert.AreEqual("AtraccionDesc", atraccionResponse.Descripcion);
        Assert.AreEqual(20, atraccionResponse.CapacidadLibre);

        // validación ObtenerIncidenciaResponse
        Assert.IsNotNull(atraccionResponse.IncidenciasActivas);
        Assert.AreEqual(1, atraccionResponse.IncidenciasActivas.Count);

        var incidenciaResponse = atraccionResponse.IncidenciasActivas[0];
        Assert.AreEqual(10, incidenciaResponse.Id);
        Assert.AreEqual("Incidencia1", incidenciaResponse.Nombre);
        Assert.AreEqual("Descripción", incidenciaResponse.Descripcion);
        Assert.AreEqual(fechaIncidencia, incidenciaResponse.Fecha);
    }

    [TestMethod]
    public void ObtenerEventosNoFinalizados_False_DevuelveTodosCorrectamente()
    {
        var fechaIncidencia = DateTime.Now.AddHours(-1);
        var eventoNoFinalizado = CrearEventoConAtraccionEIncidenciaNoFinalizado(fechaIncidencia);

        var eventoFinalizado = new EventoEspecial("EventoFinalizado", new DateTime(2020, 1, 1, 10, 0, 0), 80, 30) { Id = 2 };
        eventoFinalizado.AgregarAtraccionesIncluidas([]);

        var eventos = new List<EventoEspecial> { eventoNoFinalizado, eventoFinalizado };

        _gestorEventosEspeciales.Setup(g => g.ObtenerEventos(false)).Returns(eventos);

        var result = _controlador.ObtenerEventosNoFinalizados(false);
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult, "Expected OkObjectResult");

        var response = okResult.Value as ObtenerEventosEspecialesResponse;
        Assert.IsNotNull(response, "Expected ObtenerEventosEspecialesResponse");
        Assert.AreEqual(2, response.EventosEspeciales.Count);

        // validación primer evento (no finalizado)
        var eventoResponse1 = response.EventosEspeciales[0];
        Assert.AreEqual(1, eventoResponse1.Id);
        Assert.AreEqual("Evento1", eventoResponse1.Nombre);
        Assert.AreEqual(new DateTime(2030, 1, 1, 10, 0, 0), eventoResponse1.FechaInicio);
        Assert.AreEqual(new DateTime(2030, 1, 1, 14, 0, 0), eventoResponse1.FechaFin);
        Assert.AreEqual(100, eventoResponse1.Aforo);
        Assert.AreEqual(50, eventoResponse1.CostoAdicional);

        var atraccionesResponse1 = eventoResponse1.AtraccionesIncluidas;
        Assert.IsNotNull(atraccionesResponse1);
        Assert.AreEqual(1, atraccionesResponse1.Count);

        var atraccionResponse1 = atraccionesResponse1[0];
        Assert.AreEqual(5, atraccionResponse1.Id);
        Assert.AreEqual("Atraccion1", atraccionResponse1.Nombre);
        Assert.AreEqual(TipoDeAtraccion.Espectaculo.ToString(), atraccionResponse1.TipoDeAtraccion);
        Assert.AreEqual(5, atraccionResponse1.EdadMinima);
        Assert.AreEqual(20, atraccionResponse1.CapacidadMaxima);
        Assert.AreEqual("AtraccionDesc", atraccionResponse1.Descripcion);

        Assert.IsNotNull(atraccionResponse1.IncidenciasActivas);
        Assert.AreEqual(1, atraccionResponse1.IncidenciasActivas.Count);

        var incidenciaResponse1 = atraccionResponse1.IncidenciasActivas[0];
        Assert.AreEqual(10, incidenciaResponse1.Id);
        Assert.AreEqual("Incidencia1", incidenciaResponse1.Nombre);
        Assert.AreEqual("Descripción", incidenciaResponse1.Descripcion);
        Assert.AreEqual(fechaIncidencia, incidenciaResponse1.Fecha);

        // validación segundo evento (finalizado)
        var eventoResponse2 = response.EventosEspeciales[1];
        Assert.AreEqual(2, eventoResponse2.Id);
        Assert.AreEqual("EventoFinalizado", eventoResponse2.Nombre);
        Assert.AreEqual(new DateTime(2020, 1, 1, 10, 0, 0), eventoResponse2.FechaInicio);
        Assert.AreEqual(new DateTime(2020, 1, 1, 14, 0, 0), eventoResponse2.FechaFin);
        Assert.AreEqual(80, eventoResponse2.Aforo);
        Assert.AreEqual(30, eventoResponse2.CostoAdicional);

        var atraccionesResponse2 = eventoResponse2.AtraccionesIncluidas;
        Assert.IsNotNull(atraccionesResponse2);
        Assert.AreEqual(0, atraccionesResponse2.Count);
    }
}
