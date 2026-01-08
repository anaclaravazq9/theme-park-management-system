using System.Linq.Expressions;
using Dominio;
using Dominio.Enums;
using Excepciones;
using IRepositorios;
using IServicios;
using Moq;
using Servicios.Gestores;

namespace Tests.ServiciosTests.GestoresTests;

[TestClass]
public class GestorRecompensasTests
{
    private Mock<IRepositorio<Recompensa>>? _repoRecompensas;
    private Mock<IRepositorio<Canje>>? _repoCanjes;
    private Mock<IRepositorio<Usuario>>? _repoUsuarios;
    private Mock<IServicioFechaHora>? _servicioFechaHora;
    private Mock<IServicioPuntuacion>? _servicioPuntuacion;
    private readonly DateTime _fechaValida = new DateTime(2025, 10, 26);
    private Usuario _visitante = null;
    private Recompensa _recompensaValida = null;
    private List<Recompensa>? _recompensas;
    private List<Canje>? _canjes;

    [TestInitialize]
    public void Setup()
    {
        _repoRecompensas = new Mock<IRepositorio<Recompensa>>();
        _repoCanjes = new Mock<IRepositorio<Canje>>();
        _repoUsuarios = new Mock<IRepositorio<Usuario>>();
        _servicioFechaHora = new Mock<IServicioFechaHora>();
        _servicioPuntuacion = new Mock<IServicioPuntuacion>();
        _visitante =
            Usuario.CrearVisitante("ana", "martinez", "ana@gmail.com", "contra123$", new DateTime(1990, 5, 15));
        _recompensaValida = new Recompensa("Recompensa de prueba", "Descripción de la recompensa de prueba", 100, 10,
            Dominio.Enums.NivelMembresia.Estandar);
        _recompensas =
        [
            new Recompensa("Gorra oficial", "Gorra negra con logo", 100, 5, NivelMembresia.Estandar) { Id = 1 },
            new Recompensa("Sticker Pack", "Pack de stickers", 50, 10, null) { Id = 2 }
        ];
        _canjes =
        [
            new Canje(new DateTime(2025, 10, 27)!, _visitante!, _recompensaValida!) { Id = 1 },
            new Canje(new DateTime(2025, 10, 28), _visitante!, _recompensaValida!) { Id = 2 }
        ];

        _servicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(_fechaValida);
        _servicioPuntuacion!.Setup(s => s.ObtenerEstrategiasDisponibles(true))
            .Returns(["Combo"]);
    }

    private GestorRecompensas CrearGestor()
    {
        return new GestorRecompensas(
            _repoRecompensas!.Object,
            _repoCanjes!.Object,
            _repoUsuarios!.Object,
            _servicioPuntuacion!.Object,
            _servicioFechaHora!.Object);
    }

    [TestMethod]
    public void Constructor_InicializaGestor()
    {
        var gestor = CrearGestor();
        Assert.IsNotNull(gestor);
    }

    [TestMethod]
    public void DarDeAlta_RecompensaValida_AgregaAlRepositorio()
    {
        var gestor = CrearGestor();

        gestor.DarDeAlta(_recompensaValida);

        _repoRecompensas!.Verify(r => r.Agregar(It.Is<Recompensa>(x => x == _recompensaValida)), Times.Once);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void DarDeAlta_RecompensaNull_LanzaExcepcion()
    {
        var gestor = CrearGestor();
        gestor.DarDeAlta(null);
    }

    [TestMethod]
    public void RealizarCanje_DecrementaStockYRegistraPuntos()
    {
        ConfigurarRecompensaValida();
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>())).Returns(_visitante);

        _visitante.AgregarRegistroPuntuacion(_fechaValida, 150, _recompensaValida.Nombre, "Combo");
        _recompensaValida.Id = 1;

        var gestor = CrearGestor();

        var canje = gestor.RealizarCanje(_recompensaValida.Id, _visitante);

        // Stock decrementado
        Assert.AreEqual(9, _recompensaValida.CantidadDisponible);

        // Canje agregado con datos correctos
        _repoCanjes!.Verify(c => c.Agregar(It.Is<Canje>(x =>
            x.Visitante.Id == _visitante.Id &&
            x.Recompensa.Id == _recompensaValida.Id &&
            x.FechaCanje == _fechaValida)), Times.Once);

        // Puntos resultantes: 150 - 100 = 50
        Assert.AreEqual(50, _visitante.ObtenerPuntos());

        Assert.IsNotNull(canje);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RealizarCanje_RecompensaInexistente_LanzaExcepcion()
    {
        ConfigurarRecompensaInexistente();
        _visitante.AgregarRegistroPuntuacion(_fechaValida, 150, _recompensaValida.Nombre, "Combo");

        var gestor = CrearGestor();
        gestor.RealizarCanje(999, _visitante);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RealizarCanje_SinStock_LanzaExcepcion()
    {
        _recompensaValida = new Recompensa("Sticker", "Pack", 10, 1, null) { Id = 2 };
        ConfigurarRecompensaValida();

        _recompensaValida.DecrementarCantidadDisponible();

        _visitante.AgregarRegistroPuntuacion(_fechaValida, 50, _recompensaValida.Nombre, "Combo");
        var gestor = CrearGestor();
        gestor.RealizarCanje(_recompensaValida.Id, _visitante);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RealizarCanje_PuntosInsuficientes_LanzaInvalidOperation()
    {
        ConfigurarRecompensaValida();
        _visitante.AgregarRegistroPuntuacion(_fechaValida, 1, _recompensaValida.Nombre, "Combo");

        var gestor = CrearGestor();
        gestor.RealizarCanje(_recompensaValida.Id, _visitante);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RealizarCanje_MembresiaInsuficiente_LanzaInvalidOperation()
    {
        _recompensaValida = new Recompensa("VIP Box", "Premium", 50, 3, NivelMembresia.Vip) { Id = 3 };
        ConfigurarRecompensaValida();
        _visitante.AgregarRegistroPuntuacion(_fechaValida, 100, _recompensaValida.Nombre, "Combo");

        var gestor = CrearGestor();
        gestor.RealizarCanje(_recompensaValida.Id, _visitante);
    }

    [TestMethod]
    public void ObtenerRecompensa_DevuelveRecompensaExistente()
    {
        _repoRecompensas!
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Recompensa, bool>>>()))
            .Returns(_recompensaValida!);

        var gestor = CrearGestor();
        var resultado = gestor.ObtenerRecompensa(1);

        _repoRecompensas.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(_recompensaValida!.Id, resultado.Id);
        Assert.AreEqual("Recompensa de prueba", resultado.Nombre);
        Assert.AreEqual(100, resultado.CostoPuntos);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void ObtenerRecompensa_CuandoNoExiste_LanzaKeyNotFoundException()
    {
        _repoRecompensas!
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Recompensa, bool>>>()))
            .Returns((Recompensa?)null);

        var gestor = CrearGestor();
        gestor!.ObtenerRecompensa(999);
    }

    [TestMethod]
    public void ObtenerRecompensas_DevuelveListaDeRecompensas()
    {
        _repoRecompensas!
            .Setup(r => r.ObtenerTodos(null))
            .Returns(_recompensas!);

        var gestor = CrearGestor();
        var resultado = gestor!.ObtenerRecompensas();

        _repoRecompensas.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
        Assert.AreEqual("Gorra oficial", resultado[0].Nombre);
        Assert.AreEqual("Sticker Pack", resultado[1].Nombre);
    }

    [TestMethod]
    public void ObtenerRecompensas_SinDatos_DevuelveListaVacia()
    {
        _repoRecompensas!
            .Setup(r => r.ObtenerTodos(null))
            .Returns([]);

        var gestor = CrearGestor();
        var resultado = gestor!.ObtenerRecompensas();

        _repoRecompensas.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void ObtenerRecompensasDisponibles_DevuelveSoloRecompensasConStock()
    {
        var recompensasConStock = new List<Recompensa>
        {
            new Recompensa("Gorra oficial", "Gorra negra con logo", 100, 5, NivelMembresia.Estandar) { Id = 1 },
            new Recompensa("Sticker Pack", "Pack de stickers", 50, 10, null) { Id = 2 }
        };

        _repoRecompensas!
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Recompensa, bool>>>()))
            .Returns(recompensasConStock);

        var gestor = CrearGestor();
        var resultado = gestor!.ObtenerRecompensasDisponibles();

        _repoRecompensas.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
        Assert.IsTrue(resultado.All(r => r.CantidadDisponible > 0));
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void ObtenerRecompensasDisponibles_SinStock_LanzaExcepcion()
    {
        _repoRecompensas!
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Recompensa, bool>>>()))
            .Returns([]);

        var gestor = CrearGestor();
        gestor!.ObtenerRecompensasDisponibles();
    }

    [TestMethod]
    public void ObtenerCanjes_DevuelveListaDeCanjes()
    {
        _repoCanjes!
            .Setup(r => r.ObtenerTodos(null))
            .Returns(_canjes!);

        var gestor = CrearGestor();
        var resultado = gestor!.ObtenerCanjes();

        _repoRecompensas!.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
        Assert.AreEqual(new DateTime(2025, 10, 27), resultado[0].FechaCanje);
        Assert.AreEqual(new DateTime(2025, 10, 28), resultado[1].FechaCanje);
    }

    [TestMethod]
    public void ObtenerCanjes_SinDatos_DevuelveListaVacia()
    {
        _repoCanjes!
            .Setup(r => r.ObtenerTodos(null))
            .Returns([]);

        var gestor = CrearGestor();
        var resultado = gestor!.ObtenerCanjes();

        _repoCanjes.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void ObtenerCanjesDeUsuario_DevuelveCanjesDelUsuario()
    {
        var otroVisitante = Usuario.CrearVisitante("pedro", "gomez", "pedro@gmail.com", "contra456$", new DateTime(1995, 3, 20));
        var canjesDelVisitante = new List<Canje>
        {
            new Canje(new DateTime(2025, 10, 27), _visitante!, _recompensaValida!) { Id = 1 },
            new Canje(new DateTime(2025, 10, 28), _visitante!, _recompensaValida!) { Id = 2 }
        };

        _repoCanjes!
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Canje, bool>>>()))
            .Returns(canjesDelVisitante);

        var gestor = CrearGestor();
        var resultado = gestor!.ObtenerCanjesDeUsuario(_visitante);

        _repoCanjes.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
        Assert.IsTrue(resultado.All(c => c.Visitante.Id == _visitante.Id));
    }

    [TestMethod]
    public void ObtenerCanjesDeUsuario_UsuarioSinCanjes_DevuelveListaVacia()
    {
        _repoCanjes!
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Canje, bool>>>()))
            .Returns([]);

        var gestor = CrearGestor();
        var resultado = gestor!.ObtenerCanjesDeUsuario(_visitante);

        _repoCanjes.VerifyAll();
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void ObtenerCanjesDeUsuario_UsuarioNull_LanzaExcepcion()
    {
        var gestor = CrearGestor();
        gestor!.ObtenerCanjesDeUsuario(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void RealizarCanje_UsuarioNoExisteEnRepo_LanzaExcepcion()
    {
        ConfigurarRecompensaValida();
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null); // Simular que el usuario no existe en el repo
        _visitante.AgregarRegistroPuntuacion(_fechaValida, 150, _recompensaValida.Nombre, "Combo");

        var gestor = CrearGestor();
        gestor.RealizarCanje(_recompensaValida.Id, _visitante);
    }

    // HELPERS
    private void ConfigurarRecompensaValida()
    {
        _repoRecompensas!
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Recompensa, bool>>>()))
            .Returns(_recompensaValida);
    }

    private void ConfigurarRecompensaInexistente()
    {
        _repoRecompensas!
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Recompensa, bool>>>()))
            .Returns((Recompensa)null);
    }
}
