using System.Net;
using Dominio;
using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using WebAPI.Filtros;
using RouteData = Microsoft.AspNetCore.Routing.RouteData;

namespace Tests.WebAPITests.FiltrosTests;

[TestClass]
public class FiltroAutorizacionTests
{
    private Mock<IGestorSesiones>? _gestorSesiones;
    private AuthorizationFilterContext? _contexto;
    private FiltroAutorizacion _filtro = new FiltroAutorizacion(TipoRol.Visitante);

    [TestInitialize]
    public void Setup()
    {
        _gestorSesiones = new Mock<IGestorSesiones>();
    }

    [TestMethod]
    public void Constructor_CreaFiltroAutorizacion()
    {
        Assert.IsNotNull(_filtro);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("guid-invalido")]
    public void OnAuthorization_ConTokenInvalido_RetornaUnauthorized(string token)
    {
        CrearContexto(token);
        _filtro.OnAuthorization(_contexto!);
        var response = _contexto.Result;
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, ((ObjectResult)response).StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_ConTokenSinSesionOUsuarioAsociado_RetornaUnauthorized()
    {
        var token = Guid.NewGuid().ToString();
        CrearContexto(token);
        _gestorSesiones.Setup(g => g.TokenValido(token)).Returns(false);
        _filtro.OnAuthorization(_contexto!);
        var response = _contexto.Result;
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, ((ObjectResult)response).StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_ConTokenValidoPeroSinRolRequerido_RetornaForbidden()
    {
        var token = Guid.NewGuid().ToString();
        CrearContexto(token);
        _gestorSesiones.Setup(g => g.TokenValido(token)).Returns(true);
        _gestorSesiones.Setup(g => g.SesionAutorizada(token, TipoRol.Visitante)).Returns(false);
        _filtro.OnAuthorization(_contexto!);
        var response = _contexto.Result;
        Assert.AreEqual((int)HttpStatusCode.Forbidden, ((ObjectResult)response).StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_CuandoHayAutenticacionYAutorizacion_PasaElFiltro()
    {
        var usuario = new Usuario { Id = 1, Nombre = "Usuario" };
        var token = Guid.NewGuid().ToString();
        CrearContexto(token, new Dictionary<object, object>());
        _gestorSesiones.Setup(g => g.TokenValido(token)).Returns(true);
        _gestorSesiones.Setup(g => g.SesionAutorizada(token, TipoRol.Visitante)).Returns(true);
        _gestorSesiones.Setup(g => g.ObtenerUsuarioPorToken(token)).Returns(usuario);
        _filtro.OnAuthorization(_contexto!);

        var response = _contexto.Result;
        Assert.IsNull(response);
    }

    [TestMethod]
    public void OnAuthorization_CuandoHayAutenticacionYAutorizacion_GuardaUsuarioEnDiccionarioTemporal()
    {
        var usuario = new Usuario { Id = 1, Nombre = "Usuario" };
        var token = Guid.NewGuid().ToString();
        CrearContexto(token);
        _gestorSesiones.Setup(g => g.TokenValido(token)).Returns(true);
        _gestorSesiones.Setup(g => g.SesionAutorizada(token, TipoRol.Visitante)).Returns(true);
        _gestorSesiones.Setup(g => g.ObtenerUsuarioPorToken(token)).Returns(usuario);
        _filtro.OnAuthorization(_contexto!);

        Assert.AreEqual(usuario, _contexto.HttpContext.Items["usuario"]);
    }

    [TestMethod]
    public void OnAuthorization_CuandoGestorLanzaExcepcion_Retorna500()
    {
        var token = Guid.NewGuid().ToString();
        CrearContexto(token);
        _gestorSesiones.Setup(g => g.TokenValido(token)).Throws(new Exception());
        _filtro.OnAuthorization(_contexto!);
        var response = _contexto.Result;
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, ((ObjectResult)response).StatusCode);
    }

    [TestMethod]
    public void OnAuthorizationConVariosRoles_UsuarioConRolValido_PasaElFiltro()
    {
        var usuario = new Usuario { Id = 1, Nombre = "Usuario" };
        var token = Guid.NewGuid().ToString();
        CrearContexto(token);
        _gestorSesiones.Setup(g => g.TokenValido(token)).Returns(true);
        _gestorSesiones.Setup(g => g.SesionAutorizada(token, TipoRol.Visitante)).Returns(false);
        _gestorSesiones.Setup(g => g.SesionAutorizada(token, TipoRol.Administrador)).Returns(true);
        _gestorSesiones.Setup(g => g.ObtenerUsuarioPorToken(token)).Returns(usuario);

        _filtro = new FiltroAutorizacion(TipoRol.Visitante, TipoRol.Administrador);
        _filtro.OnAuthorization(_contexto!);

        var response = _contexto.Result;
        Assert.IsNull(response);
    }

    [TestMethod]
    public void OnAuthorizationConVariosRoles_UsuarioSinRolesValido_RetornaForbidden()
    {
        var token = Guid.NewGuid().ToString();
        CrearContexto(token);
        _gestorSesiones.Setup(g => g.TokenValido(token)).Returns(true);
        _gestorSesiones.Setup(g => g.SesionAutorizada(token, TipoRol.Visitante)).Returns(false);
        _gestorSesiones.Setup(g => g.SesionAutorizada(token, TipoRol.Administrador)).Returns(false);

        var filtroMultiRoles = new FiltroAutorizacion(TipoRol.Visitante, TipoRol.Administrador);
        filtroMultiRoles.OnAuthorization(_contexto!);

        var response = _contexto.Result;
        Assert.AreEqual((int)HttpStatusCode.Forbidden, ((ObjectResult)response).StatusCode);
    }

    private void CrearContexto(
        string? token = null,
        IDictionary<object, object>? items = null)
    {
        var httpContext = new DefaultHttpContext();

        if(token != null)
        {
            httpContext.Request.Headers["Authorization"] = token;
        }

        if(items != null)
        {
            foreach(var item in items)
            {
                httpContext.Items[item.Key] = item.Value;
            }
        }

        httpContext.RequestServices = new ServiceCollection()
            .AddSingleton(_gestorSesiones!.Object)
            .BuildServiceProvider();

        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        _contexto = new AuthorizationFilterContext(actionContext, []);
    }
}
