using Dominio;
using IServicios;
using IServicios.IGestores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorUsuariosTests
{
    private ControladorUsuarios? _controladorUsuarios;
    private Usuario? _usuario;
    private PerfilUsuarioResponse? _perfilUsuarioResponse;
    private readonly List<(string Email, string Nombre, string Apellido, int Puntos)> _rankingDePrueba = [("juan@mail.com", "Juan", "Pérez", 100), ("ana@mail.com", "Ana", "Gómez", 80)];

    [TestInitialize]
    public void Setup()
    {
        _usuario = Usuario.CrearVisitante("Marcos", "López", "marcos@gmail.com", "contra", new DateTime(2003, 4, 5));
        _perfilUsuarioResponse = new PerfilUsuarioResponse(_usuario);
    }

    [TestMethod]
    public void AutoregistrarUsuario_DevuelveRespuestaNoNula()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.AutoregistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestAutoregistro();
        var resultado = _controladorUsuarios.AutoregistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.IsNotNull(respuesta);
    }

    [TestMethod]
    public void AutoregistrarUsuario_DevuelveNombreCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.AutoregistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestAutoregistro();
        var resultado = _controladorUsuarios.AutoregistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Nombre, respuesta.Nombre);
    }

    [TestMethod]
    public void AutoregistrarUsuario_DevuelveApellidoCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.AutoregistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestAutoregistro();
        var resultado = _controladorUsuarios.AutoregistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Apellido, respuesta.Apellido);
    }

    [TestMethod]
    public void AutoregistrarUsuario_DevuelveEmailCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.AutoregistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestAutoregistro();
        var resultado = _controladorUsuarios.AutoregistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Email, respuesta.Email);
    }

    [TestMethod]
    public void AutoregistrarUsuario_DevuelveFechaNacimientoCorrecta()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.AutoregistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestAutoregistro();
        var resultado = _controladorUsuarios.AutoregistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.FechaNacimiento, respuesta.FechaNacimiento);
    }

    [TestMethod]
    public void AutoregistrarUsuario_DevuelvePulseraCorrecta()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.AutoregistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestAutoregistro();
        var resultado = _controladorUsuarios.AutoregistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.IsNotNull(respuesta.Pulsera);
    }

    [TestMethod]
    public void RegistrarUsuario_DevuelveRespuestaNoNula()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestRegistro();
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.IsNotNull(respuesta);
    }

    [TestMethod]
    public void RegistrarUsuario_DevuelveNombreCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestRegistro();
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Nombre, respuesta.Nombre);
    }

    [TestMethod]
    public void RegistrarUsuario_DevuelveApellidoCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestRegistro();
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Apellido, respuesta.Apellido);
    }

    [TestMethod]
    public void RegistrarUsuario_DevuelveEmailCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestRegistro();
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Email, respuesta.Email);
    }

    [TestMethod]
    public void RegistrarUsuario_DevuelveRolCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestRegistro();
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Roles.First(), respuesta.Roles.First());
    }

    [TestMethod]
    public void RegistrarUsuario_DevuelveFechaNacimientoCorrecta()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestRegistro();
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.FechaNacimiento, respuesta.FechaNacimiento);
    }

    [TestMethod]
    public void RegistrarUsuario_DevuelveMembresiaCorrecta()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = CrearRequestRegistro();
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Membresia, respuesta.Membresia);
    }

    [TestMethod]
    public void RegistrarUsuario_NoVisitante_DevuelveSinFechaNacimiento()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = new RegistrarUsuarioRequest()
        {
            Nombre = "Ana",
            Apellido = "Gómez",
            Email = "ana@gmail.com",
            Contrasena = "contra",
            Roles = ["Operador"]
        };
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(null, respuesta.FechaNacimiento);
    }

    [TestMethod]
    public void RegistrarUsuario_NoVisitante_DevuelveSinMembresia()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = new RegistrarUsuarioRequest()
        {
            Nombre = "Ana",
            Apellido = "Gómez",
            Email = "ana@gmail.com",
            Contrasena = "contra",
            Roles = ["Operador"]
        };
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(null, respuesta.Membresia);
    }

    [TestMethod]
    public void RegistrarUsuario_NoVisitante_DevuelveSinPulsera()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns((Usuario u) => u);
        _controladorUsuarios = CrearControlador(gestorUsuarios);

        var request = new RegistrarUsuarioRequest()
        {
            Nombre = "Ana",
            Apellido = "Gómez",
            Email = "ana@gmail.com",
            Contrasena = "contra",
            Roles = ["Operador"]
        };
        var resultado = _controladorUsuarios.RegistrarUsuario(request).Result as CreatedResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(null, respuesta.Pulsera);
    }

    [TestMethod]
    public void ModificarPerfil_DevuelveNombreModificado()
    {
        var usuarioModificado = CrearUsuarioModificado();
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ModificarPerfil(It.IsAny<Usuario>(), It.IsAny<string>()))
            .Returns(usuarioModificado);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var request = CrearRequestModificar(usuarioModificado);
        var resultado = _controladorUsuarios.ModificarPerfil(request).Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(usuarioModificado.Nombre, respuesta.Nombre);
    }

    [TestMethod]
    public void ModificarPerfil_DevuelveApellidoModificado()
    {
        var usuarioModificado = CrearUsuarioModificado();
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ModificarPerfil(It.IsAny<Usuario>(), It.IsAny<string>()))
            .Returns(usuarioModificado);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var request = CrearRequestModificar(usuarioModificado);
        var resultado = _controladorUsuarios.ModificarPerfil(request).Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(usuarioModificado.Apellido, respuesta.Apellido);
    }

    [TestMethod]
    public void ModificarPerfil_DevuelveEmailModificado()
    {
        var usuarioModificado = CrearUsuarioModificado();
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ModificarPerfil(It.IsAny<Usuario>(), It.IsAny<string>()))
            .Returns(usuarioModificado);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var request = CrearRequestModificar(usuarioModificado);
        var resultado = _controladorUsuarios.ModificarPerfil(request).Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(usuarioModificado.Email, respuesta.Email);
    }

    [TestMethod]
    public void ModificarPerfil_DevuelveFechaNacimientoCorrecta()
    {
        var usuarioModificado = CrearUsuarioModificado();
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ModificarPerfil(It.IsAny<Usuario>(), It.IsAny<string>()))
            .Returns(usuarioModificado);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var request = CrearRequestModificar(usuarioModificado);
        var resultado = _controladorUsuarios.ModificarPerfil(request).Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(usuarioModificado.FechaNacimiento, respuesta.FechaNacimiento);
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelveIdCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Id, respuesta.Id);
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelveNombreCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Nombre, respuesta.Nombre);
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelveApellidoCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Apellido, respuesta.Apellido);
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelveEmailCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Email, respuesta.Email);
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelveRolCorrecto()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Roles.First(), respuesta.Roles.First());
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelveFechaNacimientoCorrecta()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.FechaNacimiento, respuesta.FechaNacimiento);
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelveMembresiaCorrecta()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(_perfilUsuarioResponse.Membresia, respuesta.Membresia);
    }

    [TestMethod]
    public void ObtenerPerfil_DevuelvePuntosCorrectos()
    {
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, null, _usuario);

        var resultado = _controladorUsuarios.ObtenerPerfil().Result as OkObjectResult;
        var respuesta = resultado.Value as PerfilUsuarioResponse;
        Assert.AreEqual(0, respuesta.Puntos);
    }

    [TestMethod]
    public void ObtenerRankingDiario_DevuelveCantidadCorrecta()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        servicioPuntuacion
            .Setup(s => s.CalcularRanking())
            .Returns(_rankingDePrueba);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion);

        var resultado = _controladorUsuarios.ObtenerRankingDiario().Result as OkObjectResult;
        var respuesta = resultado?.Value as RankingDiarioResponse;
        Assert.AreEqual(_rankingDePrueba.Count, respuesta.Ranking.Count);
    }

    [TestMethod]
    public void ObtenerRankingDiario_PrimerLugarCorrecto()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        servicioPuntuacion
            .Setup(s => s.CalcularRanking())
            .Returns(_rankingDePrueba);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion);

        var resultado = _controladorUsuarios.ObtenerRankingDiario().Result as OkObjectResult;
        var respuesta = resultado?.Value as RankingDiarioResponse;

        Assert.AreEqual(_rankingDePrueba[0].Email, respuesta.Ranking[0].Email);
        Assert.AreEqual(_rankingDePrueba[0].Nombre, respuesta.Ranking[0].Nombre);
        Assert.AreEqual(_rankingDePrueba[0].Apellido, respuesta.Ranking[0].Apellido);
    }

    [TestMethod]
    public void ObtenerRankingDiario_PrimerLugarPuntosCorrecto()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        servicioPuntuacion
            .Setup(s => s.CalcularRanking())
            .Returns(_rankingDePrueba);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion);

        var resultado = _controladorUsuarios.ObtenerRankingDiario().Result as OkObjectResult;
        var respuesta = resultado?.Value as RankingDiarioResponse;

        Assert.AreEqual(_rankingDePrueba[0].Puntos, respuesta.Ranking[0].Puntos);
    }

    [TestMethod]
    public void ObtenerRankingDiario_RankingVacio_DevuelveVacio()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        servicioPuntuacion
            .Setup(s => s.CalcularRanking())
            .Returns([]);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion);

        var resultado = _controladorUsuarios.ObtenerRankingDiario().Result as OkObjectResult;
        var respuesta = resultado?.Value as RankingDiarioResponse;
        Assert.AreEqual(0, respuesta.Ranking.Count);
    }

    [TestMethod]
    public void ConsultarHistorial_DevuelveHistorialPuntos_ConFechaOk()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ObtenerHistorialPuntuacion(It.IsAny<int>()))
            .Returns((int id) => _usuario.HistorialPuntuacion.ToList());

        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion, _usuario);
        _usuario.AgregarRegistroPuntuacion(DateTime.Today, -10, "canje", "Atracción");

        var resultado = _controladorUsuarios.ConsultarHistorialPuntuacion().Result as OkObjectResult;
        var respuesta = resultado?.Value as HistorialPuntuacionResponse;
        var primerRegistro = respuesta.Historial.First();
        Assert.AreEqual(DateTime.Today, primerRegistro.Fecha);
    }

    [TestMethod]
    public void ConsultarHistorial_DevuelveHistorialPuntos_ConPuntosOk()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ObtenerHistorialPuntuacion(It.IsAny<int>()))
            .Returns((int id) => _usuario.HistorialPuntuacion.ToList());

        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion, _usuario);
        _usuario.AgregarRegistroPuntuacion(DateTime.Today, -10, "canje", "Atracción");

        var resultado = _controladorUsuarios.ConsultarHistorialPuntuacion().Result as OkObjectResult;
        var respuesta = resultado?.Value as HistorialPuntuacionResponse;
        var primerRegistro = respuesta.Historial.First();
        Assert.AreEqual(-10, primerRegistro.Puntos);
    }

    [TestMethod]
    public void ConsultarHistorial_DevuelveHistorialPuntos_ConOrigenOk()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ObtenerHistorialPuntuacion(It.IsAny<int>()))
            .Returns((int id) => _usuario.HistorialPuntuacion.ToList());

        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion, _usuario);
        _usuario.AgregarRegistroPuntuacion(DateTime.Today, -10, "canje", "Atracción");

        var resultado = _controladorUsuarios.ConsultarHistorialPuntuacion().Result as OkObjectResult;
        var respuesta = resultado?.Value as HistorialPuntuacionResponse;
        var primerRegistro = respuesta.Historial.First();
        Assert.AreEqual("canje", primerRegistro.Origen);
    }

    [TestMethod]
    public void ConsultarHistorial_DevuelveHistorialPuntos_ConEstrategiaOk()
    {
        var servicioPuntuacion = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        var gestorUsuarios = new Mock<IGestorUsuarios>(MockBehavior.Strict);
        gestorUsuarios
            .Setup(g => g.ObtenerHistorialPuntuacion(It.IsAny<int>()))
            .Returns((int id) => _usuario.HistorialPuntuacion.ToList());

        _controladorUsuarios = CrearControlador(gestorUsuarios, servicioPuntuacion, _usuario);
        _usuario.AgregarRegistroPuntuacion(DateTime.Today, -10, "canje", "Atracción");

        var resultado = _controladorUsuarios.ConsultarHistorialPuntuacion().Result as OkObjectResult;
        var respuesta = resultado?.Value as HistorialPuntuacionResponse;
        var primerRegistro = respuesta.Historial.First();
        Assert.AreEqual("Atracción", primerRegistro.EstrategiaActiva);
    }

    private ControladorUsuarios CrearControlador(Mock<IGestorUsuarios> gestorMock, Mock<IServicioPuntuacion>? servicioMock = null, Usuario? usuario = null)
    {
        if(servicioMock == null)
        {
            servicioMock = new Mock<IServicioPuntuacion>(MockBehavior.Strict);
        }

        var controlador = new ControladorUsuarios(gestorMock.Object, servicioMock.Object);
        controlador.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        if(usuario != null)
        {
            controlador.ControllerContext.HttpContext.Items["usuario"] = usuario;
        }

        return controlador;
    }

    private AutoregistrarUsuarioRequest CrearRequestAutoregistro()
    {
        return new AutoregistrarUsuarioRequest
        {
            Nombre = _usuario.Nombre,
            Apellido = _usuario.Apellido,
            Email = _usuario.Email,
            Contrasena = "contra",
            FechaNacimiento = _usuario.FechaNacimiento!.Value
        };
    }

    private RegistrarUsuarioRequest CrearRequestRegistro()
    {
        return new RegistrarUsuarioRequest
        {
            Nombre = _usuario.Nombre,
            Apellido = _usuario.Apellido,
            Email = _usuario.Email,
            Contrasena = "contra",
            Roles = ["Visitante"],
            FechaNacimiento = _usuario.FechaNacimiento!.Value,
            Membresia = "Estandar"
        };
    }

    private ModificarPerfilRequest CrearRequestModificar(Usuario usuario)
    {
        return new ModificarPerfilRequest
        {
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            Contrasena = "contra",
            FechaNacimiento = usuario.FechaNacimiento!.Value
        };
    }

    private Usuario CrearUsuarioModificado()
    {
        var modificado =
            Usuario.CrearVisitante("Marcos", "Gómez", "marcos@gmail.com", "contra", new DateTime(2003, 4, 5));
        modificado.Id = _usuario.Id;
        return modificado;
    }
}
