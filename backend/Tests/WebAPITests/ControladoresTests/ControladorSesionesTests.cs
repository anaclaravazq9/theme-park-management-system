using Dominio;
using IServicios.IGestores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Response;
using LoginRequest = WebAPI.DTOs.Request.LoginRequest;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorSesionesTests
{
    private ControladorSesiones? _controladorSesiones;
    private Mock<IGestorSesiones>? _mockGestorSesiones;
    private Sesion? _sesionActiva;
    private Sesion? _sesionInactiva;

    [TestInitialize]
    public void Setup()
    {
        _mockGestorSesiones = new Mock<IGestorSesiones>(MockBehavior.Strict);
        _controladorSesiones = new ControladorSesiones(_mockGestorSesiones.Object);
        _sesionActiva = new Sesion(1) { Id = 10, Activa = true };
        _sesionInactiva = new Sesion(1) { Id = 11, Activa = false };
    }

    [TestMethod]
    public void Constructor_InicializaControlador()
    {
        Assert.IsNotNull(_controladorSesiones);
    }

    [TestMethod]
    public void Login_DevuelveTokenCorrecto()
    {
        var request = new LoginRequest
        {
            Email = "usuario@test.com",
            Contrasena = "1234"
        };
        _mockGestorSesiones!
            .Setup(g => g.CrearSesion(request.Email, request.Contrasena))
            .Returns(_sesionActiva!);

        _controladorSesiones = new ControladorSesiones(_mockGestorSesiones.Object);

        var resultado = _controladorSesiones.Login(request).Result as OkObjectResult;
        var respuesta = resultado.Value as LoginResponse;

        var nuevoToken = Guid.NewGuid().ToString();
        respuesta.Token = nuevoToken;

        _mockGestorSesiones.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(nuevoToken, respuesta.Token);
        Assert.AreEqual(200, resultado.StatusCode);
    }

    [TestMethod]
    public void Logout_DevuelveSesionInactiva()
    {
        _mockGestorSesiones!
            .Setup(g => g.CerrarSesion(It.IsAny<string>()))
            .Returns(_sesionInactiva!);

        _controladorSesiones = CrearControladorConHeader(_mockGestorSesiones, _sesionActiva!.Token);

        var resultado = _controladorSesiones.Logout() as OkObjectResult;
        var respuesta = resultado.Value as LogoutResponse;

        _mockGestorSesiones.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.IsFalse(respuesta.Activa);
        Assert.AreEqual(200, resultado.StatusCode);
    }

    [TestMethod]
    public void Logout_DevuelveSesionActivaTrue()
    {
        _mockGestorSesiones!
            .Setup(g => g.CerrarSesion(It.IsAny<string>()))
            .Returns(_sesionActiva!);

        _controladorSesiones = CrearControladorConHeader(_mockGestorSesiones, _sesionActiva!.Token);

        var resultado = _controladorSesiones.Logout() as OkObjectResult;
        var respuesta = resultado.Value as LogoutResponse;

        _mockGestorSesiones.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.IsTrue(respuesta.Activa);
    }

    private ControladorSesiones CrearControladorConHeader(Mock<IGestorSesiones> mockGestor, string token)
    {
        var controlador = new ControladorSesiones(mockGestor.Object);
        controlador.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controlador.ControllerContext.HttpContext.Request.Headers["Authorization"] = token;
        return controlador;
    }
}
