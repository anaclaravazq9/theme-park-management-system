using System.Net;
using Excepciones;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using WebAPI.Filtros;

namespace Tests.WebAPITests.FiltrosTests;
[TestClass]
public class FiltroExcepcionesTests
{
    private ExceptionContext? _contexto;
    private readonly FiltroExcepciones _filtro = new FiltroExcepciones();

    [TestInitialize]
    public void Setup()
    {
        _contexto = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            Array.Empty<IFilterMetadata>());
    }

    [TestMethod]
    public void Constructor_CreaFiltroExcepciones_()
    {
        Assert.IsNotNull(_filtro);
    }

    [TestMethod]
    public void OnException_RespondeErrorInterno_SiLaExcepcionNoEstaRegistrada()
    {
        _contexto.Exception = new Exception("No registrada");
        _filtro.OnException(_contexto);

        var respuesta = _contexto.Result as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.AreEqual("500", ObtenerStatusCode(respuesta.Value!));
        Assert.AreEqual("Ocurrió un error inesperado", ObtenerMensaje(respuesta.Value!));
    }

    [TestMethod]
    public void OnException_RespondeConflict_SiLaExcepcionEsInvalidOperation()
    {
        _contexto.Exception = new InvalidOperationException("Operación inválida");
        _filtro.OnException(_contexto);

        var respuesta = _contexto.Result as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.AreEqual("409", ObtenerStatusCode(respuesta.Value!));
        Assert.AreEqual("La operación no es válida", ObtenerMensaje(respuesta.Value!));
    }

    [TestMethod]
    public void OnException_RespondeNotFound_SiLaExcepcionEsKeyNotFoundException()
    {
        _contexto.Exception = new KeyNotFoundException("No se encontró la entidad");
        _filtro.OnException(_contexto);

        var respuesta = _contexto.Result as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.AreEqual("404", ObtenerStatusCode(respuesta.Value!));
        Assert.AreEqual("No se encontró el recurso solicitado", ObtenerMensaje(respuesta.Value!));
    }

    [TestMethod]
    public void OnException_RespondeBadRequest_SiLaExcepcionEsArgumentException()
    {
        _contexto.Exception = new ArgumentException("Argumentos inválidos");
        _filtro.OnException(_contexto);

        var respuesta = _contexto.Result as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.AreEqual("400", ObtenerStatusCode(respuesta.Value!));
        Assert.AreEqual("Hubo un problema con los datos proporcionados", ObtenerMensaje(respuesta.Value!));
    }

    [TestMethod]
    public void OnException_RespondeBadRequestConMensajeEspecifico_SiLaExcepcionEsExcepcionDeArgumento()
    {
        _contexto.Exception = new ExcepcionDeArgumento("Argumento inválido");
        _filtro.OnException(_contexto);

        var respuesta = _contexto.Result as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.AreEqual("400", ObtenerStatusCode(respuesta.Value!));
        Assert.AreEqual("Argumento inválido", ObtenerMensaje(respuesta.Value!));
    }

    [TestMethod]
    public void OnException_RespondeConflictConMensajeEspecífico_SiLaExcepcionEsExcepcionDeNegocio()
    {
        _contexto.Exception = new ExcepcionDeNegocio("Operación inválida");
        _filtro.OnException(_contexto);

        var respuesta = _contexto.Result as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.AreEqual("409", ObtenerStatusCode(respuesta.Value!));
        Assert.AreEqual("Operación inválida", ObtenerMensaje(respuesta.Value!));
    }

    [TestMethod]
    public void OnException_RespondeNotFoundConMensajeEspecífico_SiLaExcepcionEsExcepcionNoEncontrado()
    {
        _contexto.Exception = new ExcepcionNoEncontrado("No se encontró la entidad");
        _filtro.OnException(_contexto);

        var respuesta = _contexto.Result as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.AreEqual("404", ObtenerStatusCode(respuesta.Value!));
        Assert.AreEqual("No se encontró la entidad", ObtenerMensaje(respuesta.Value!));
    }

    private string ObtenerStatusCode(object value) =>
        value.GetType().GetProperty("StatusCode").GetValue(value).ToString();

    private string ObtenerMensaje(object value) =>
        value.GetType().GetProperty("Message").GetValue(value).ToString();
}
