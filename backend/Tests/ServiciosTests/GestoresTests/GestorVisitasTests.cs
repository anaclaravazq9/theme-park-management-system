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
public class GestorVisitasTests
{
    private Mock<IRepositorio<Visita>>? _repoVisitas;
    private Mock<IRepositorio<Atraccion>>? _repoAtracciones;
    private Mock<IRepositorio<Usuario>>? _repoUsuarios;
    private Mock<IRepositorio<EventoEspecial>>? _repoEventos;
    private Mock<IServicioFechaHora>? _servicioFechaHora;
    private Mock<IServicioPuntuacion>? _servicioPuntuacion;
    private readonly DateTime _fechaSistema = DateTime.Now.AddYears(3);
    private readonly Usuario _visitanteValido = Usuario.CrearVisitante("Marcos", "López", "marcos@lopez.com", "1122", new DateTime(2003, 4, 5));
    private Ticket? _ticketValido;
    private readonly Atraccion _atraccionValida = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 12, 100, "desc") { Id = 1 };

    [TestInitialize]
    public void Setup()
    {
        _repoVisitas = new Mock<IRepositorio<Visita>>();
        _repoAtracciones = new Mock<IRepositorio<Atraccion>>();
        _repoUsuarios = new Mock<IRepositorio<Usuario>>();
        _repoEventos = new Mock<IRepositorio<EventoEspecial>>();
        _servicioFechaHora = new Mock<IServicioFechaHora>();
        _servicioPuntuacion = new Mock<IServicioPuntuacion>();

        _ticketValido = new TicketGeneral(_fechaSistema);
        _visitanteValido.AgregarTicket(_ticketValido);
    }

    private GestorVisitas CrearGestor()
    {
        _servicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(_fechaSistema);
        return new GestorVisitas(
            _repoVisitas.Object,
            _repoAtracciones.Object,
            _repoUsuarios.Object,
            _repoEventos.Object,
            _servicioFechaHora.Object,
            _servicioPuntuacion.Object);
    }

    [TestMethod]
    public void Constructor_InicializaGestor()
    {
        IGestorVisitas gestor = CrearGestor();
        Assert.IsNotNull(gestor);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_UsuarioYTicketValidos_CreaVisita()
    {
        ConfigurarEscenarioBasico();

        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_UsuarioYTicketValidos_AgregaVisitaAlRepositorio()
    {
        ConfigurarEscenarioBasico();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        _repoVisitas.Verify(r => r.Agregar(It.IsAny<Visita>()), Times.Once);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarIngresoConTicket_CuandoNoExisteUsuario_LanzaExcepcion()
    {
        _repoUsuarios.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns([]);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarIngresoConTicket_LanzaExcepcion_SiAtraccionInexistente()
    {
        ConfigurarUsuarioValido();
        _repoAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RegistrarIngresoConTicket_UsuarioConVisitaActiva_LanzaExcepcion()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        _repoVisitas.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([new Visita(_fechaSistema, _visitanteValido, _atraccionValida, _ticketValido!, false)]);

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_UsuarioYTicketValidos_OcupaCupoDeAtraccion()
    {
        ConfigurarEscenarioBasico();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.AreEqual(_atraccionValida.CapacidadMaxima - 1, _atraccionValida.CapacidadLibre);
    }

    [TestMethod]
    public void RegistrarIngreso_EventoEspecialActivo_FueDuranteEventoEspecialTrue()
    {
        var evento = new EventoEspecial("Fiesta de Verano", _fechaSistema, 10, 100)
        {
            AtraccionesIncluidas = [_atraccionValida]
        };
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        _repoEventos.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns([new EventoEspecial()
            {
                FechaYHoraInicio = _fechaSistema,
                FechaYHoraFin = _fechaSistema.AddHours(4),
                AtraccionesIncluidas = [_atraccionValida]
            }

            ]);
        ConfigurarVisitasVacias();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        _repoVisitas.Verify(r => r.Agregar(It.Is<Visita>(v => v.FueDuranteEventoEspecial)), Times.Once);
    }

    [TestMethod]
    public void RegistrarIngresoConPulsera_UsuarioConTicketValido_CreaVisita()
    {
        ConfigurarEscenarioBasico();

        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void RegistrarIngresoConPulsera_UsuarioConTicketValido_AgregaVisitaAlRepositorio()
    {
        ConfigurarEscenarioBasico();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        _repoVisitas.Verify(r => r.Agregar(It.IsAny<Visita>()), Times.Once);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarIngresoConPulsera_LanzaExcepcion_SiUsuarioInexistente()
    {
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarIngresoConPulsera_LanzaExcepcion_SiAtraccionInexistente()
    {
        ConfigurarUsuarioValido();
        _repoAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RegistrarIngresoConPulsera_UsuarioConVisitaActiva_LanzaExcepcion()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        _repoVisitas.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([new Visita(_fechaSistema, _visitanteValido, _atraccionValida, _ticketValido!, false)]);

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngresoConPulsera_UsuarioConTicketValido_OcupaCupoDeAtraccion()
    {
        ConfigurarEscenarioBasico();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        Assert.AreEqual(_atraccionValida.CapacidadMaxima - 1, _atraccionValida.CapacidadLibre);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void RegistrarIngreso_TipoDeIdentificadorInvalido_LanzaExcepcion()
    {
        var gestor = CrearGestor();
        var ticketInvalido = Guid.NewGuid();
        gestor.RegistrarIngreso("OtroTipo", ticketInvalido, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarEgresoConTicket_RegistraFechaEgresoEnVisitaActiva()
    {
        var visitaActiva = new Visita(_fechaSistema.AddMinutes(-10), _visitanteValido, _atraccionValida, _ticketValido!, false);

        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        _repoVisitas.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([visitaActiva]);
        _atraccionValida.OcuparCupo(); // Simular que el visitante ocupa la atracción

        var gestor = CrearGestor();

        var visita = gestor.RegistrarEgreso("Ticket", _ticketValido.QR, _atraccionValida.Id);

        Assert.IsTrue(visita.HaFinalizado());
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarEgresoConTicket_LanzaExcepcion_SiUsuarioInexistente()
    {
        _repoUsuarios.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns([]);
        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarEgresoConTicket_LanzaExcepcion_SiAtraccionInexistente()
    {
        ConfigurarUsuarioValido();
        _repoAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);
        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RegistrarEgresoConTicket_LanzaError_SiNoHayVisitaActiva()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarVisitasVacias();
        _atraccionValida.OcuparCupo(); // Simular que el visitante ocupa la atracción

        var gestor = CrearGestor();

        gestor.RegistrarEgreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarEgresoConTicket_DesocupaCupoDeAtraccion()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        _repoVisitas.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([new Visita(_fechaSistema.AddMinutes(-1), _visitanteValido, _atraccionValida, _ticketValido!, false)]);
        _atraccionValida.OcuparCupo(); // Simular que el visitante ocupa la atracción

        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.AreEqual(_atraccionValida.CapacidadMaxima, _atraccionValida.CapacidadLibre);
    }

    [TestMethod]
    public void RegistrarEgresoConPulsera_RegistraFechaEgresoEnVisitaActiva()
    {
        var visitaActiva = new Visita(_fechaSistema.AddMinutes(-10), _visitanteValido, _atraccionValida, _ticketValido!, false);
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        _repoVisitas.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([visitaActiva]);
        _atraccionValida.OcuparCupo(); // Simular que el visitante ocupa la atracción

        var gestor = CrearGestor();

        var visita = gestor.RegistrarEgreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);

        Assert.IsTrue(visita.HaFinalizado());
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarEgresoConPulsera_LanzaExcepcion_SiUsuarioInexistente()
    {
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);
        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarEgresoConValue_LanzaExcepcion_SiAtraccionInexistente()
    {
        ConfigurarUsuarioValido();
        _repoAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);
        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RegistrarEgresoConPulsera_LanzaError_SiNoHayVisitaActiva()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarVisitasVacias();
        _atraccionValida.OcuparCupo(); // Simular que el visitante ocupa la atracción

        var gestor = CrearGestor();

        gestor.RegistrarEgreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarEgresoConPulsera_DesocupaCupoDeAtraccion()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        _repoVisitas.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([new Visita(_fechaSistema.AddMinutes(-1), _visitanteValido, _atraccionValida, _ticketValido!, false)]);
        _atraccionValida.OcuparCupo(); // Simular que el visitante ocupa la atracción

        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        Assert.AreEqual(_atraccionValida.CapacidadMaxima, _atraccionValida.CapacidadLibre);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void RegistrarEgreso_TipoDeIdentificadorInvalido_LanzaExcepcion()
    {
        var gestor = CrearGestor();
        gestor.RegistrarEgreso("OtroTipo", Guid.NewGuid(), _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarEgreso_AsignaPuntos()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        _repoVisitas.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([new Visita(_fechaSistema.AddMinutes(-1), _visitanteValido, _atraccionValida, _ticketValido!, false)]);
        _atraccionValida.OcuparCupo();
        _servicioPuntuacion
            .Setup(s => s.AsignarPuntos(It.IsAny<Visita>()))
            .Callback<Visita>(v =>
            {
                v.Visitante.AgregarRegistroPuntuacion(_fechaSistema, 10, "Atracción: Montaña Rusa", "Atracción");
            });

        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.AreEqual(10, _visitanteValido.HistorialPuntuacion.Last().Puntos);
    }

    [TestMethod]
    public void ReporteUsoAtracciones_RetornaDiccionarioConConteoDeUsos()
    {
        var otraAtraccion = new Atraccion("Casa del Terror", TipoDeAtraccion.ZonaInteractiva, 15, 50, "miedo") { Id = 2 };
        _ticketValido.Fecha = _fechaSistema.AddDays(-2);
        var visitas = new List<Visita>
        {
            new Visita(_fechaSistema.AddDays(-2), _visitanteValido, _atraccionValida, _ticketValido!, false) { FechaYHoraEgreso = _fechaSistema },
            new Visita(_fechaSistema.AddDays(-2), _visitanteValido, _atraccionValida, _ticketValido!, false) { FechaYHoraEgreso = _fechaSistema },
            new Visita(_fechaSistema.AddDays(-2), _visitanteValido, otraAtraccion, _ticketValido!, false) { FechaYHoraEgreso = _fechaSistema }
        };

        _repoVisitas
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns(visitas);
        _repoAtracciones.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(
            [_atraccionValida, otraAtraccion]);

        var gestor = CrearGestor();
        var reporte = gestor.GenerarReporteUsoAtracciones(_fechaSistema.AddDays(-3), _fechaSistema);

        var esperado = new List<(int IdAtraccion, string NombreAtraccion, int CantidadVisitas)>
        {
            (_atraccionValida.Id, _atraccionValida.Nombre, 2),
            (otraAtraccion.Id, otraAtraccion.Nombre, 1)
        };

        CollectionAssert.AreEquivalent(
            esperado.Select(e => (e.IdAtraccion, e.NombreAtraccion, e.CantidadVisitas)).ToList(),
            reporte.Select(r => (r.IdAtraccion, r.NombreAtraccion, r.CantidadVisitas)).ToList());
    }

    [TestMethod]
    public void ReporteUsoAtracciones_SinFechasRetornaTodasLasVisitas()
    {
        var otraAtraccion = new Atraccion("Casa del Terror", TipoDeAtraccion.ZonaInteractiva, 15, 50, "miedo") { Id = 2 };
        _ticketValido.Fecha = _fechaSistema.AddDays(-2);
        var otroTicket = new TicketGeneral(_fechaSistema.AddDays(-10));
        _visitanteValido.AgregarTicket(otroTicket);
        var visitas = new List<Visita>
        {
            new Visita(_fechaSistema.AddDays(-2), _visitanteValido, _atraccionValida, _ticketValido!, false) { FechaYHoraEgreso = _fechaSistema.AddDays(-2) },
            new Visita(_fechaSistema.AddDays(-10), _visitanteValido, otraAtraccion, otroTicket!, false) { FechaYHoraEgreso = _fechaSistema.AddDays(-10) }
        };

        _repoVisitas
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns(visitas);
        _repoAtracciones.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(
            [_atraccionValida, otraAtraccion]);

        var gestor = CrearGestor();
        var reporte = gestor.GenerarReporteUsoAtracciones(null, null);

        Assert.AreEqual(1, reporte.First().CantidadVisitas);
        Assert.AreEqual(1, reporte.Last().CantidadVisitas);
    }

    [TestMethod]
    public void ReporteUsoAtracciones_SinFechaInicio_RetornaTodasLasVisitasHastaFin()
    {
        var otraAtraccion = new Atraccion("Casa del Terror", TipoDeAtraccion.ZonaInteractiva, 15, 50, "miedo") { Id = 2 };
        _ticketValido.Fecha = _fechaSistema;
        var otroTicket = new TicketGeneral(_fechaSistema.AddDays(-10));
        _visitanteValido.AgregarTicket(otroTicket);
        var visitas = new List<Visita>
        {
            new Visita(_fechaSistema, _visitanteValido, _atraccionValida, _ticketValido!, false) { FechaYHoraEgreso = _fechaSistema },
            new Visita(_fechaSistema.AddDays(-10), _visitanteValido, otraAtraccion, otroTicket!, false) { FechaYHoraEgreso = _fechaSistema.AddDays(-10) }
        };

        _repoVisitas
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns(visitas);
        _repoAtracciones.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(
            [_atraccionValida, otraAtraccion]);

        var gestor = CrearGestor();
        var reporte = gestor.GenerarReporteUsoAtracciones(null, _fechaSistema.AddDays(-1));

        Assert.AreEqual(0, reporte.First().CantidadVisitas);
        Assert.AreEqual(1, reporte.Last().CantidadVisitas);
    }

    [TestMethod]
    public void ReporteUsoAtracciones_SinFechaFin_RetornaTodasLasVisitasDesdeInicio()
    {
        var otraAtraccion = new Atraccion("Casa del Terror", TipoDeAtraccion.ZonaInteractiva, 15, 50, "miedo") { Id = 2 };
        _ticketValido.Fecha = _fechaSistema;
        var otroTicket = new TicketGeneral(_fechaSistema.AddDays(-10));
        _visitanteValido.AgregarTicket(otroTicket);
        var visitas = new List<Visita>
        {
            new Visita(_fechaSistema, _visitanteValido, _atraccionValida, _ticketValido!, false) { FechaYHoraEgreso = _fechaSistema },
            new Visita(_fechaSistema.AddDays(-10), _visitanteValido, otraAtraccion, otroTicket!, false) { FechaYHoraEgreso = _fechaSistema.AddDays(-10) }
        };

        _repoVisitas
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns(visitas);
        _repoAtracciones.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(
            [_atraccionValida, otraAtraccion]);

        var gestor = CrearGestor();
        var reporte = gestor.GenerarReporteUsoAtracciones(_fechaSistema, null);

        Assert.AreEqual(1, reporte.First().CantidadVisitas);
        Assert.AreEqual(0, reporte.Last().CantidadVisitas);
    }

    [TestMethod]
    public void ReporteUsoAtracciones_SinVisitas_ConAtraccion_RetornaConteoCero()
    {
        ConfigurarVisitasVacias();
        _repoAtracciones!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns([_atraccionValida]);

        var gestor = CrearGestor();
        var reporte = gestor.GenerarReporteUsoAtracciones(_fechaSistema.AddDays(-2), _fechaSistema);
        Assert.AreEqual(0, reporte.First().CantidadVisitas);
    }

    [TestMethod]
    public void ReporteUsoAtracciones_SinVisitasNiAtraccion_RetornaVacio()
    {
        ConfigurarVisitasVacias();
        _repoAtracciones.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(
            []);

        var gestor = CrearGestor();
        var reporte = gestor.GenerarReporteUsoAtracciones(_fechaSistema.AddDays(-2), _fechaSistema);

        Assert.AreEqual(0, reporte.Count);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void ReporteUsoAtracciones_DaError_SiFechaInicioPosteriorAActual()
    {
        var gestor = CrearGestor();
        gestor.GenerarReporteUsoAtracciones(_fechaSistema.AddDays(1), _fechaSistema);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void ReporteUsoAtracciones_DaError_SiFechaFinPosteriorAActual()
    {
        var gestor = CrearGestor();
        gestor.GenerarReporteUsoAtracciones(_fechaSistema, _fechaSistema.AddDays(2));
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void ReporteUsoAtracciones_DaError_SiFechaInicioPosteriorAFin()
    {
        var gestor = CrearGestor();
        gestor.GenerarReporteUsoAtracciones(_fechaSistema, _fechaSistema.AddDays(-2));
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void RegistrarIngresoConTicket_HayVisitantesPeroSinEseQr_LanzaExcepcion()
    {
        var visitanteSinEseQr = Usuario.CrearVisitante("Ana", "Paz", "ana@p.com", "pw", new DateTime(2000, 1, 1));
        var otroTicket = new TicketGeneral(_fechaSistema);
        visitanteSinEseQr.AgregarTicket(otroTicket);

        _repoUsuarios!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns([visitanteSinEseQr]);

        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        ConfigurarVisitasVacias();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido!.QR, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RegistrarEgresoConTicket_UsuarioTieneVisitaFinalizada_NoHayActivaYLanza()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        var visitaFinalizada = new Visita(_fechaSistema.AddMinutes(-30), _visitanteValido, _atraccionValida, _ticketValido!, false)
        {
            FechaYHoraEgreso = _fechaSistema.AddMinutes(-10)
        };
        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([visitaFinalizada]);

        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Ticket", _ticketValido!.QR, _atraccionValida.Id);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void RegistrarEgresoConTicket_UsuarioTieneVisitaActivaPeroEnOtraAtraccion_Lanza()
    {
        ConfigurarUsuarioValido();
        var otraAtraccion = new Atraccion("Casa del Terror", TipoDeAtraccion.ZonaInteractiva, 10, 50, "desc") { Id = 99 };
        _repoAtracciones!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(_atraccionValida);
        var visitaActivaOtraAtraccion = new Visita(_fechaSistema.AddMinutes(-5), _visitanteValido, otraAtraccion, _ticketValido!, false);
        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([visitaActivaOtraAtraccion]);

        var gestor = CrearGestor();
        gestor.RegistrarEgreso("Ticket", _ticketValido!.QR, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngreso_EventoActivoQueNoIncluyeAtraccion_NoMarcaDuranteEvento()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        var eventoActivoSinAtraccion = new EventoEspecial
        {
            FechaYHoraInicio = _fechaSistema.AddMinutes(-30),
            FechaYHoraFin = _fechaSistema.AddHours(3),
            AtraccionesIncluidas = [] // no contiene la atracción
        };
        _repoEventos!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns([eventoActivoSinAtraccion]);
        ConfigurarVisitasVacias();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido!.QR, _atraccionValida.Id);

        _repoVisitas!.Verify(r => r.Agregar(It.Is<Visita>(v => !v.FueDuranteEventoEspecial)), Times.Once);
    }

    [TestMethod]
    public void RegistrarIngreso_EventoIncluyeAtraccionPeroNoActivo_NoMarcaDuranteEvento()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        var eventoNoActivoConAtraccion = new EventoEspecial
        {
            FechaYHoraInicio = _fechaSistema.AddHours(5), // futuro
            FechaYHoraFin = _fechaSistema.AddHours(9),
            AtraccionesIncluidas = [_atraccionValida]
        };
        _repoEventos!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns([eventoNoActivoConAtraccion]);
        ConfigurarVisitasVacias();

        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido!.QR, _atraccionValida.Id);

        _repoVisitas!.Verify(r => r.Agregar(It.Is<Visita>(v => !v.FueDuranteEventoEspecial)), Times.Once);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_FiltraPorRolYQr_SeleccionaVisitanteCorrecto()
    {
        _ticketValido = new TicketGeneral(_fechaSistema);
        _visitanteValido.Roles.Clear();
        _visitanteValido.Roles.Add(TipoRol.Visitante);
        _visitanteValido.Tickets.Clear();
        _visitanteValido.AgregarTicket(_ticketValido);
        var roles = new List<TipoRol> { TipoRol.Operador };
        var operador = new Usuario("Op", "X", "op@x.com", "pw", roles) { Id = 10 };
        var fechaNacimiento = new DateTime(2000, 1, 1);
        var visitanteSinEseQr = Usuario.CrearVisitante("Ana", "Paz", "ana@p.com", "pw", fechaNacimiento);
        visitanteSinEseQr.AgregarTicket(new TicketGeneral(_fechaSistema));

        var usuarios = new List<Usuario> { operador, visitanteSinEseQr, _visitanteValido };
        _repoUsuarios!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(usuarios);

        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        ConfigurarVisitasVacias();

        var gestor = CrearGestor();

        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);

        _repoVisitas!.Verify(r => r.Agregar(It.Is<Visita>(
            v => ReferenceEquals(v.Visitante, _visitanteValido) && v.Ticket.QR == _ticketValido.QR)), Times.Once);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_SinIncidencias_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConTicket_IncidenciaNoTemporal_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaNoTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-1), null);
        _atraccionValida.IncidenciasActivas.Add(incidenciaNoTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_IncidenciaTemporalFueraDeRango_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-10), _fechaSistema.AddDays(-5));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConTicket_IncidenciaTemporalEnCurso_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-1), _fechaSistema.AddDays(1));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngresoConPulsera_SinIncidencias_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConPulsera_IncidenciaNoTemporal_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaNoTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-1), null);
        _atraccionValida.IncidenciasActivas.Add(incidenciaNoTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngresoConPulsera_IncidenciaTemporalFueraDeRango_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-10), _fechaSistema.AddDays(-5));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConPulsera_IncidenciaTemporalEnCurso_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-1), _fechaSistema.AddDays(1));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConTicket_IncidenciaTemporalEnCurso_FechaIgualInicio_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema, _fechaSistema.AddDays(1));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConTicket_IncidenciaTemporalEnCurso_FechaIgualFin_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-1), _fechaSistema);
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConPulsera_IncidenciaTemporalEnCurso_FechaIgualInicio_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema, _fechaSistema.AddDays(1));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConPulsra_IncidenciaTemporalEnCurso_FechaIgualFin_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-1), _fechaSistema);
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_IncidenciaTemporalFueraDeRangoAntes_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(2), _fechaSistema.AddDays(3));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_IncidenciaTemporalFueraDeRangoDespues_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-3), _fechaSistema.AddDays(-2));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void RegistrarIngresoConPulsera_IncidenciaTemporalFueraDeRangoAntes_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(2), _fechaSistema.AddDays(3));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void RegistrarIngresoConPulsera_IncidenciaTemporalFueraDeRangoDespues_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-3), _fechaSistema.AddDays(-2));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConPulsera_IncidenciaTemporalEnCurso_FechaIgualFin_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-1), _fechaSistema);
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_IncidenciaTemporalSoloPrimeraCondicionFalse_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(1), _fechaSistema.AddDays(2));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void RegistrarIngresoConTicket_IncidenciaTemporalSoloSegundaCondicionFalse_PermiteIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-2), _fechaSistema.AddDays(-1));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        var visita = gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConPulsera_IncidenciaTemporalEnCurso_Estricto_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-2), _fechaSistema.AddDays(2));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Pulsera", _visitanteValido.Pulsera.Value, _atraccionValida.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void RegistrarIngresoConTicket_IncidenciaTemporalEnCurso_Estricto_BloqueaIngreso()
    {
        ConfigurarEscenarioBasico();
        var incidenciaTemporal = new Incidencia("Falla", "desc", _fechaSistema.AddDays(-2), _fechaSistema.AddDays(2));
        _atraccionValida.IncidenciasActivas.Add(incidenciaTemporal);
        var gestor = CrearGestor();
        gestor.RegistrarIngreso("Ticket", _ticketValido.QR, _atraccionValida.Id);
    }

    private void ConfigurarUsuarioValido()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_visitanteValido);
        _repoUsuarios!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns([_visitanteValido]);
    }

    private void ConfigurarAtraccionValida()
    {
        _repoAtracciones!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(_atraccionValida);
    }

    private void ConfigurarEventosVacios()
    {
        _repoEventos!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns([]);
    }

    private void ConfigurarVisitasVacias()
    {
        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>>()))
            .Returns([]);
    }

    private void ConfigurarEscenarioBasico()
    {
        ConfigurarUsuarioValido();
        ConfigurarAtraccionValida();
        ConfigurarEventosVacios();
        ConfigurarVisitasVacias();
    }
}
