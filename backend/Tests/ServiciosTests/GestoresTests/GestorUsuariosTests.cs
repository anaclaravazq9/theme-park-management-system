using System.Linq.Expressions;
using Dominio;
using Dominio.Enums;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;
using Moq;
using Servicios.Gestores;

namespace Tests.ServiciosTests.GestoresTests;

[TestClass]
public class GestorUsuariosTests
{
    private Mock<IRepositorio<Usuario>>? _repoUsuarios;
    private Mock<IServicioFechaHora>? _servicioFechaHora;
    private readonly DateTime _fechaSistema = DateTime.Now.AddYears(1);
    private Usuario _usuario = null;
    private Usuario _usuarioAdmin = null;

    [TestInitialize]
    public void Setup()
    {
        _repoUsuarios = new Mock<IRepositorio<Usuario>>();
        _servicioFechaHora = new Mock<IServicioFechaHora>();
        _usuario = Usuario.CrearVisitante("Ana", "Pérez", "ana@correo.com", "1234", new DateTime(2000, 5, 5));
        _usuarioAdmin = new Usuario("Ana", "Pérez", "ana@correo.com", "1234", [TipoRol.Administrador]);
    }

    private GestorUsuarios CrearGestor()
    {
        _servicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(_fechaSistema);
        return new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);
    }

    [TestMethod]
    public void Constructor_InicializaGestor()
    {
        IGestorUsuarios gestor = CrearGestor();
        Assert.IsNotNull(gestor);
    }

    [TestMethod]
    public void AutoregistrarUsuario_VisitanteValidoAgregaUsuario()
    {
        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(false);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);
        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        var usuarioRegistrado = gestor.AutoregistrarUsuario(_usuario);

        Assert.IsNotNull(usuarioRegistrado);
        Assert.AreEqual(_usuario.Email, usuarioRegistrado.Email);
        _repoUsuarios.Verify(r => r.Agregar(_usuario), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void AutoregistrarUsuario_MailYaExisteLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(true);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);
        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.AutoregistrarUsuario(_usuario);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void AutoregistrarUsuario_FechaNacimientoFuturaLanzaExcepcion()
    {
        var fechaNacimientoFutura = _fechaSistema.AddDays(1);
        var usuarioInvalido = Usuario.CrearVisitante("Ana", "Pérez", "ana@correo.com", "1234", fechaNacimientoFutura);
        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(false);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);

        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.AutoregistrarUsuario(usuarioInvalido);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void AutoregistrarUsuario_NoEsVisitanteLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(false);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);
        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.AutoregistrarUsuario(_usuarioAdmin);
    }

    [TestMethod]
    public void RegistrarUsuario_UsuarioValidoAgregaUsuario()
    {
        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(false);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);
        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        var usuarioRegistrado = gestor.RegistrarUsuario(_usuarioAdmin);

        Assert.IsNotNull(usuarioRegistrado);
        Assert.AreEqual(_usuarioAdmin.Email, usuarioRegistrado.Email);
        _repoUsuarios.Verify(r => r.Agregar(_usuarioAdmin), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarUsuario_MailYaExisteLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(true);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);
        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.RegistrarUsuario(_usuarioAdmin);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void RegistrarUsuario_FechaNacimientoFuturaLanzaExcepcion()
    {
        var fechaNacimientoFutura = _fechaSistema.AddDays(1);
        var usuarioInvalido = Usuario.CrearVisitante("Ana", "Pérez", "ana@correo.com", "1234", fechaNacimientoFutura);
        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(false);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);
        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.RegistrarUsuario(usuarioInvalido);
    }

    [TestMethod]
    public void ModificarPerfil_UsuarioExistenteSeActualizaCorrectamente()
    {
        _usuarioAdmin.Id = 1;
        var usuarioModificado = Usuario.CrearParaActualizar("Ana María", "Pérez Gómez", "ana.actualizado@correo.com");
        usuarioModificado.Id = _usuarioAdmin.Id;

        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuarioAdmin);

        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(false);

        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);

        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        var usuarioActualizado = gestor.ModificarPerfil(usuarioModificado, "1234nueva");

        Assert.IsNotNull(usuarioActualizado);
        Assert.AreEqual("Ana María", usuarioActualizado.Nombre);
        Assert.AreEqual("ana.actualizado@correo.com", usuarioActualizado.Email);
        _repoUsuarios.Verify(r => r.Actualizar(_usuarioAdmin), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void ModificarPerfil_UsuarioNoExisteLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);

        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.ModificarPerfil(_usuario, "1234");
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void ModificarPerfil_EmailDuplicadoLanzaExcepcion()
    {
        _usuarioAdmin.Id = 1;

        var usuarioModificado = Usuario.CrearParaActualizar("Ana", "Pérez", "duplicado@correo.com");

        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuarioAdmin);

        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(true);

        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.ModificarPerfil(usuarioModificado, "1234");
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void ModificarPerfil_FechaNacimientoFuturaLanzaExcepcion()
    {
        _usuario.Id = 1;

        var usuarioModificado = Usuario.CrearVisitante("Ana", "Pérez", "ana@correo.com", "1234", _fechaSistema.AddDays(1));
        usuarioModificado.Id = 1;

        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);

        _repoUsuarios!.Setup(r => r.Existe(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(false);

        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);

        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);

        gestor.ModificarPerfil(usuarioModificado, "1234");
    }

    [TestMethod]
    public void ObtenerHistorialPuntos_RetornaHistorialDelUsuario()
    {
        _usuario.AgregarRegistroPuntuacion(_fechaSistema, -2, "canje", "Atracción");
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);

        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);

        var gestor = new GestorUsuarios(_repoUsuarios.Object, _servicioFechaHora.Object);
        var historial = gestor.ObtenerHistorialPuntuacion(_usuario.Id);
        Assert.IsNotNull(historial);
        Assert.AreEqual(-2, historial.First().Puntos);
    }
}
