using Dominio;
using Dominio.Enums;
using Excepciones;
using IRepositorios;
using IServicios;
using Moq;
using Servicios.Gestores;

namespace Tests.ServiciosTests.GestoresTests;

[TestClass]
public class GestorEventosEspecialesTests
{
    private Mock<IRepositorio<Atraccion>>? _mockRepositorioAtracciones;
    private Mock<IRepositorio<EventoEspecial>>? _mockRepositorioEventosEspeciales;
    private Mock<IServicioFechaHora>? _mockServicioFechaHora;
    private GestorEventosEspeciales? _gestorEventosEspeciales;

    [TestInitialize]
    public void Setup()
    {
        _mockRepositorioAtracciones = new Mock<IRepositorio<Atraccion>>();
        _mockRepositorioEventosEspeciales = new Mock<IRepositorio<EventoEspecial>>();
        _mockServicioFechaHora = new Mock<IServicioFechaHora>();
        _gestorEventosEspeciales = new GestorEventosEspeciales(_mockRepositorioEventosEspeciales.Object,
            _mockRepositorioAtracciones.Object, _mockServicioFechaHora.Object);
    }

    private EventoEspecial CrearEventoEspecialConId(int id = 1, DateTime fechaHora = default)
    {
        if(fechaHora == default)
        {
            fechaHora = DateTime.Now.AddYears(10);
        }

        return new EventoEspecial("evento", fechaHora, 100, 50) { Id = id };
    }

    private Atraccion CrearAtraccionConId(int id = 1, string nombre = "atraccion1")
    {
        return new Atraccion(nombre, TipoDeAtraccion.MontanaRusa, 10, 50, "desc") { Id = id };
    }

    [TestMethod]
    public void Constructor_InicializaGestor()
    {
        Assert.IsNotNull(_gestorEventosEspeciales);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void CrearEventoEspecial_LanzaExcepcion_SiEventoEsNulo()
    {
        var listaIdsAtracciones = new List<int> { 1, 2, 3 };
        _gestorEventosEspeciales.CrearEventoEspecial(null, listaIdsAtracciones);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearEventoEspecial_LanzaExcepcion_SiListaDeAtraccionesEsNula()
    {
        var evento = CrearEventoEspecialConId();
        _gestorEventosEspeciales.CrearEventoEspecial(evento, null);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CrearEventoEspecial_LanzaExcepcion_SiNombreYaExiste()
    {
        var eventoRepetido = CrearEventoEspecialConId();
        var listaIdsAtracciones = new List<int> { 1, 2 };

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(true);

        _gestorEventosEspeciales.CrearEventoEspecial(eventoRepetido, listaIdsAtracciones);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CrearEventoEspecial_LanzaExcepcion_SiFechaNoEsPosteriorALaActual()
    {
        var fechaActual = new DateTime(2024, 6, 1);
        var evento = CrearEventoEspecialConId(1, fechaActual);
        var listaIdsAtracciones = new List<int> { 1, 2 };

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaActual);

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CrearEventoEspecial_LanzaExcepcion_SiAtraccionTieneIncidenciaTemporalQueCoincideConFechasDelEvento()
    {
        var fechaInicioEvento = new DateTime(2026, 1, 10);
        var fechaFinEvento = new DateTime(2026, 1, 12);
        var evento = CrearEventoEspecialConId(1, fechaInicioEvento);
        evento.FechaYHoraFin = fechaFinEvento;
        var listaIdsAtracciones = new List<int> { 1 };

        var incidenciaTemporal = new Incidencia("temp", "desc", new DateTime(2026, 1, 9), new DateTime(2026, 1, 11));
        var atraccion = CrearAtraccionConId();
        atraccion.IncidenciasActivas.Add(incidenciaTemporal);

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaInicioEvento.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    public void CrearEventoEspecial_NoLanzaExcepcion_SiNoHayIncidenciasTemporales()
    {
        var fechaInicioEvento = new DateTime(2026, 1, 10);
        var fechaFinEvento = new DateTime(2026, 1, 12);
        var evento = CrearEventoEspecialConId(1, fechaInicioEvento);
        evento.FechaYHoraFin = fechaFinEvento;
        var listaIdsAtracciones = new List<int> { 1 };

        var atraccion = CrearAtraccionConId();

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaInicioEvento.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    public void CrearEventoEspecial_NoLanzaExcepcion_SiIncidenciaNoEsTemporal()
    {
        var fechaInicioEvento = new DateTime(2026, 1, 10);
        var fechaFinEvento = new DateTime(2026, 1, 12);
        var evento = CrearEventoEspecialConId(1, fechaInicioEvento);
        evento.FechaYHoraFin = fechaFinEvento;
        var listaIdsAtracciones = new List<int> { 1 };

        var incidenciaNoTemporal = new Incidencia("no temp", "desc", new DateTime(2026, 1, 11), null);
        var atraccion = CrearAtraccionConId();
        atraccion.IncidenciasActivas.Add(incidenciaNoTemporal);

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaInicioEvento.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    public void CrearEventoEspecial_NoLanzaExcepcion_SiIncidenciaTemporalNoCoincideConFechasDelEvento()
    {
        var fechaInicioEvento = new DateTime(2026, 1, 10);
        var fechaFinEvento = new DateTime(2026, 1, 12);
        var evento = CrearEventoEspecialConId(1, fechaInicioEvento);
        evento.FechaYHoraFin = fechaFinEvento;
        var listaIdsAtracciones = new List<int> { 1 };

        var incidenciaTemporal = new Incidencia("temp", "desc", new DateTime(2026, 1, 1), new DateTime(2026, 1, 5));
        var atraccion = CrearAtraccionConId();
        atraccion.IncidenciasActivas.Add(incidenciaTemporal);

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaInicioEvento.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    public void CrearEventoEspecial_NoLanzaExcepcion_SiTodasLasAtraccionesExisten()
    {
        var evento = CrearEventoEspecialConId();
        var listaIdsAtracciones = new List<int> { 1, 2 };
        var atraccion1 = CrearAtraccionConId(1);
        var atraccion2 = CrearAtraccionConId(2);

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion1, atraccion2]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(DateTime.Today.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void CrearEventoEspecial_LanzaExcepcion_SiAlgunaAtraccionNoExiste()
    {
        var evento = CrearEventoEspecialConId();
        var listaIdsAtracciones = new List<int> { 1, 2 };
        var atraccion1 = CrearAtraccionConId(1); // Only one attraction returned

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion1]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(DateTime.Today.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    public void CrearEventoEspecial_AgregaAtraccionesYPersisteEvento()
    {
        var evento = CrearEventoEspecialConId();
        var listaIdsAtracciones = new List<int> { 1, 2 };

        var atraccion1 = CrearAtraccionConId();
        var atraccion2 = CrearAtraccionConId(2, "atraccion2");

        var atracciones = new List<Atraccion> { atraccion1, atraccion2 };

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns(atracciones);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(DateTime.Today);

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);

        CollectionAssert.AreEquivalent(atracciones, evento.AtraccionesIncluidas.ToList());
        _mockRepositorioEventosEspeciales.Verify(r => r.Agregar(evento), Times.Once);
    }

    [TestMethod]
    public void CrearEventoEspecial_NoLanzaExcepcion_SiIncidenciaConFechaFinNull()
    {
        var fechaInicioEvento = new DateTime(2026, 1, 10);
        var fechaFinEvento = new DateTime(2026, 1, 12);
        var evento = CrearEventoEspecialConId(1, fechaInicioEvento);
        evento.FechaYHoraFin = fechaFinEvento;
        var listaIdsAtracciones = new List<int> { 1 };

        var incidenciaSinFechaFin = new Incidencia("sin fin", "desc", new DateTime(2026, 1, 11), null);
        var atraccion = CrearAtraccionConId();
        atraccion.IncidenciasActivas.Add(incidenciaSinFechaFin);

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaInicioEvento.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    public void CrearEventoEspecial_NoLanzaExcepcion_SiIncidenciaTemporalConFechaFinPosteriorPeroFueraDeRango()
    {
        var fechaInicioEvento = new DateTime(2026, 1, 10);
        var fechaFinEvento = new DateTime(2026, 1, 12);
        var evento = CrearEventoEspecialConId(1, fechaInicioEvento);
        evento.FechaYHoraFin = fechaFinEvento;
        var listaIdsAtracciones = new List<int> { 1 };
        var fechaInicioIncidencia = fechaInicioEvento.AddDays(-3);
        var fechaFinPasadaIncidencia = fechaInicioEvento.AddDays(-1);
        var incidenciaTemporalFueraDeRango = new Incidencia("fuera rango", "desc", fechaInicioIncidencia, fechaFinPasadaIncidencia);

        var atraccion = CrearAtraccionConId();
        atraccion.IncidenciasActivas.Add(incidenciaTemporalFueraDeRango);

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns([atraccion]);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(false);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaInicioEvento.AddDays(-1));

        _gestorEventosEspeciales.CrearEventoEspecial(evento, listaIdsAtracciones);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void EliminarEventoEspecial_LanzaExcepcion_SiEventoNoExiste()
    {
        _mockRepositorioEventosEspeciales
            .Setup(r => r.Obtener(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns((EventoEspecial)null);

        _gestorEventosEspeciales.EliminarEventoEspecial(1);
    }

    [TestMethod]
    public void EliminarEventoEspecial_EliminaEventoExistente()
    {
        var evento = CrearEventoEspecialConId();

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Obtener(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(evento);

        _gestorEventosEspeciales.EliminarEventoEspecial(1);

        _mockRepositorioEventosEspeciales.Verify(r => r.Eliminar(evento), Times.Once);
    }

    [TestMethod]
    public void EliminarEventoEspecial_NoEliminaAtracciones()
    {
        var evento = CrearEventoEspecialConId();
        var atraccion = CrearAtraccionConId();
        var atraccionesIncluidas = new List<Atraccion> { atraccion };
        evento.AgregarAtraccionesIncluidas(atraccionesIncluidas);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Obtener(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(evento);

        _gestorEventosEspeciales.EliminarEventoEspecial(1);

        _mockRepositorioAtracciones.Verify(r => r.Eliminar(It.IsAny<Atraccion>()), Times.Never);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void EliminarEventoEspecial_LanzaExcepcion_SiEventoYaComenzo()
    {
        var fechaInicio = DateTime.Today.AddDays(-1);
        var evento = CrearEventoEspecialConId(1, fechaInicio);

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Obtener(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(evento);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(DateTime.Today);

        _gestorEventosEspeciales.EliminarEventoEspecial(1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void EliminarEventoEspecial_LanzaExcepcion_SiEventoFinalizo()
    {
        var fechaInicio = DateTime.Today.AddDays(-2);
        var fechaFin = DateTime.Today.AddDays(-1);
        var evento = CrearEventoEspecialConId(1, fechaInicio);
        evento.FechaYHoraFin = fechaFin;

        _mockRepositorioEventosEspeciales
            .Setup(r => r.Obtener(It.IsAny<System.Linq.Expressions.Expression<Func<EventoEspecial, bool>>>()))
            .Returns(evento);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(DateTime.Today);

        _gestorEventosEspeciales.EliminarEventoEspecial(1);
    }

    [TestMethod]
    public void ObtenerEventos_ConTrue_DevuelveLosEventosQueNoFinalizaron()
    {
        var fechaActual = new DateTime(2024, 6, 1, 12, 0, 0);
        var eventoNoFinalizado = CrearEventoEspecialConId(1, fechaActual.AddDays(-1));
        eventoNoFinalizado.FechaYHoraFin = fechaActual.AddHours(1); // no finalizado

        var eventoFinalizado = CrearEventoEspecialConId(2, fechaActual.AddDays(-2));
        eventoFinalizado.FechaYHoraFin = fechaActual.AddHours(-1); // finalizado

        var eventos = new List<EventoEspecial> { eventoNoFinalizado, eventoFinalizado };

        _mockRepositorioEventosEspeciales
            .Setup(r => r.ObtenerTodos(null))
            .Returns(eventos);

        _mockServicioFechaHora
            .Setup(s => s.ObtenerFechaActual())
            .Returns(fechaActual);

        var resultado = _gestorEventosEspeciales.ObtenerEventos(true);

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(1, resultado[0].Id);
    }

    [TestMethod]
    public void ObtenerEventos_ConFalse_DevuelveTodosLosEventos()
    {
        var fechaActual = new DateTime(2024, 6, 1, 12, 0, 0);
        var eventoNoFinalizado = CrearEventoEspecialConId(1, fechaActual.AddDays(-1));
        eventoNoFinalizado.FechaYHoraFin = fechaActual.AddHours(1); // no finalizado

        var eventoFinalizado = CrearEventoEspecialConId(2, fechaActual.AddDays(-2));
        eventoFinalizado.FechaYHoraFin = fechaActual.AddHours(-1); // finalizado

        var eventos = new List<EventoEspecial> { eventoNoFinalizado, eventoFinalizado };

        _mockRepositorioEventosEspeciales
            .Setup(r => r.ObtenerTodos(null))
            .Returns(eventos);

        var resultado = _gestorEventosEspeciales.ObtenerEventos(false);

        Assert.AreEqual(2, resultado.Count);
    }
}
