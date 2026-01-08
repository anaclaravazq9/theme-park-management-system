using System.Linq.Expressions;
using Dominio;
using Dominio.Enums;
using Excepciones;
using IRepositorios;
using IServicios.IGestores;
using Moq;
using Servicios.Gestores;

namespace Tests.ServiciosTests.GestoresTests;

[TestClass]
public class GestorSesionesTests
{
    private Mock<IRepositorio<Sesion>>? _repoSesiones;
    private Mock<IRepositorio<Usuario>>? _repoUsuarios;
    private Sesion? _sesion;
    private readonly Usuario _usuario = Usuario.CrearVisitante("Juan", "Pérez", "juan@perez.com", "contra", new DateTime(2001, 10, 19));

    [TestInitialize]
    public void Setup()
    {
        _repoSesiones = new Mock<IRepositorio<Sesion>>();
        _repoUsuarios = new Mock<IRepositorio<Usuario>>();

        _usuario.Id = 1;
        _sesion = new Sesion(_usuario.Id);
    }

    [TestMethod]
    public void Constructor_IniciializaGestorDeSesiones()
    {
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        Assert.IsNotNull(gestor);
    }

    [TestMethod]
    public void CrearSesion_CreaUnaSesionYLaGuardaEnElRepositorio()
    {
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        gestor.CrearSesion("juan@perez.com", "contra");
        _repoSesiones.Verify(r => r.Agregar(It.IsAny<Sesion>()), Times.Once);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearSesion_LanzaExcepcionSiElUsuarioNoExiste()
    {
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        gestor.CrearSesion("juan@perez.com", "contra");
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearSesion_LanzaExcepcionConContrasenaIncorrecta()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Expression<Func<Usuario, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(_usuario) ? _usuario : null;
            });
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones!.Object, _repoUsuarios.Object);
        gestor.CrearSesion("juan@perez.com", "otraContra");
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearSesion_LanzaExcepcionConMailIncorrecta()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Expression<Func<Usuario, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(_usuario) ? _usuario : null;
            });
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones!.Object, _repoUsuarios.Object);
        gestor.CrearSesion("ju@n.com", "otraContra");
    }

    [TestMethod]
    public void CerrarSesion_DesactivaLaSesion()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var sesion = gestor.CerrarSesion(_sesion.Token);
        Assert.IsFalse(sesion.Activa);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CerrarSesion_LanzaExcepcionSiSesionEstabaCerrada()
    {
        _sesion.Activa = false;
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns((Expression<Func<Sesion, bool>> predicado) =>
            {
                var f = predicado.Compile();
                return f(_sesion) ? _sesion : null;
            });
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        gestor.CerrarSesion(_sesion.Token);
    }

    [TestMethod]
    public void SesionValida_DevuelveTrueSiLaSesionExiste()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.SesionAutorizada(_sesion.Token, TipoRol.Visitante);
        Assert.IsTrue(esValida);
    }

    [TestMethod]
    public void SesionValida_DevuelveFalseSiUsuarioNoTieneElRol()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.SesionAutorizada(_sesion.Token, TipoRol.Operador);
        Assert.IsFalse(esValida);
    }

    [TestMethod]
    public void SesionValida_DevuelveFalseSiLaSesionNoExiste()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns((Sesion)null);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.SesionAutorizada(Guid.NewGuid().ToString(), TipoRol.Visitante);
        Assert.IsFalse(esValida);
    }

    [TestMethod]
    public void SesionValida_DevuelveFalseSiUsuarioNoExiste()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.SesionAutorizada(_sesion.Token, TipoRol.Operador);
        Assert.IsFalse(esValida);
    }

    [TestMethod]
    public void ObtenerUsuarioPorToken_DevuelveUsuario()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
             .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario!);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var usuarioObtenido = gestor.ObtenerUsuarioPorToken(_sesion.Token);
        Assert.AreEqual(_usuario, usuarioObtenido);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void ObtenerUsuarioPorToken_LanzaExcepcion_SiNoExisteSesion()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns((Sesion)null);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        gestor.ObtenerUsuarioPorToken(Guid.NewGuid().ToString());
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void ObtenerUsuarioPorToken_LanzaExcepcion_SiNoExisteUsuario()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        gestor.ObtenerUsuarioPorToken(_sesion.Token);
    }

    [TestMethod]
    public void TokenValido_DevuelveTrueSiLaSesionExiste()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.TokenValido(_sesion.Token);
        Assert.IsTrue(esValida);
    }

    [TestMethod]
    public void TokenValido_DevuelveFalseSiLaSesionNoExiste()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns((Sesion)null);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.TokenValido(Guid.NewGuid().ToString());
        Assert.IsFalse(esValida);
    }

    [TestMethod]
    public void TokenValido_DevuelveFalseSiLaSesionExistePeroNoEstaActiva()
    {
        _sesion.Activa = false;
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns((Expression<Func<Sesion, bool>> predicado) =>
            {
                var f = predicado.Compile();
                return f(_sesion) ? _sesion : null;
            });
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.TokenValido(_sesion.Token);
        Assert.IsFalse(esValida);
    }

    [TestMethod]
    public void TokenValido_DevuelveFalseSiUsuarioNoExiste()
    {
        _repoSesiones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Sesion, bool>>>()))
            .Returns(_sesion!);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);
        IGestorSesiones gestor = new GestorSesiones(_repoSesiones.Object, _repoUsuarios.Object);
        var esValida = gestor.TokenValido(_sesion.Token);
        Assert.IsFalse(esValida);
    }
}
