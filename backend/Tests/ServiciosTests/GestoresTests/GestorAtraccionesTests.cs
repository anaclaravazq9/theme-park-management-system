using System.Linq.Expressions;
using Dominio;
using Excepciones;
using IRepositorios;
using IServicios;
using Moq;
using Servicios.Gestores;

namespace Tests.ServiciosTests.GestoresTests;

[TestClass]
public class GestorAtraccionesTests
{
    private Mock<IRepositorio<Atraccion>>? _mockRepositorioAtracciones;
    private Mock<IRepositorio<EventoEspecial>>? _mockRepositorioEventosEspeciales;
    private Mock<IRepositorio<MantenimientoPreventivo>>? _mockRepositorioMantenimientos;
    private Mock<IServicioFechaHora>? _mockServicioFechaHora;
    private GestorAtracciones? _gestorAtracciones;

    [TestInitialize]
    public void Setup()
    {
        _mockRepositorioAtracciones = new Mock<IRepositorio<Atraccion>>();
        _mockRepositorioEventosEspeciales = new Mock<IRepositorio<EventoEspecial>>();
        _mockRepositorioMantenimientos = new Mock<IRepositorio<MantenimientoPreventivo>>();
        _mockServicioFechaHora = new Mock<IServicioFechaHora>();
        _gestorAtracciones = new GestorAtracciones(_mockRepositorioAtracciones.Object,
            _mockRepositorioEventosEspeciales.Object, _mockRepositorioMantenimientos.Object, _mockServicioFechaHora.Object);
    }

    private Atraccion CrearAtraccion(int id = 1, string nombre = "Montaña Rusa", int edadMinima = 12, int capacidadMaxima = 80, string descripcion = "desc")
    {
        return new Atraccion(nombre, Dominio.Enums.TipoDeAtraccion.MontanaRusa, edadMinima, capacidadMaxima, descripcion) { Id = id };
    }

    private Incidencia CrearIncidencia(int id = 1, string nombre = "nombreIncidencia", string descripcion = "desc", DateTime? fecha = null, DateTime? fechaFin = null)
    {
        return new Incidencia(nombre, descripcion, fecha ?? DateTime.Now, fechaFin) { Id = id };
    }

    private MantenimientoPreventivo CrearMantenimiento(DateTime? fechaInicio = null, int duracion = 2, string descripcion = "desc")
    {
        return new MantenimientoPreventivo(fechaInicio ?? DateTime.Today.AddDays(2), duracion, descripcion);
    }

    private EventoEspecial CrearEventoEspecial(string nombre = "EventoActivo", DateTime? fecha = null)
    {
        return new EventoEspecial(nombre, fecha ?? DateTime.Now, 100, 0);
    }

    [TestMethod]
    public void Constructor_InicializaGestor()
    {
        Assert.IsNotNull(_gestorAtracciones);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void CrearAtraccion_ConNull_LanzaExcepcion()
    {
        _gestorAtracciones.CrearAtraccion(null);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CrearAtraccion_NombreRepetido_LanzaExcepcion()
    {
        _mockRepositorioAtracciones
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns(true);

        var nuevaAtraccion =
            new Atraccion("Montaña Rusa", Dominio.Enums.TipoDeAtraccion.MontanaRusa, 12, 80, "descripcion");

        _gestorAtracciones.CrearAtraccion(nuevaAtraccion);
    }

    [TestMethod]
    public void CrearAtraccion_AgregaAtraccionAlRepositorio()
    {
        var nuevaAtraccion = CrearAtraccion();
        _mockRepositorioAtracciones
            .Setup(r => r.Existe(It.IsAny<System.Linq.Expressions.Expression<Func<Atraccion, bool>>>()))
            .Returns(false);

        _gestorAtracciones.CrearAtraccion(nuevaAtraccion);
        _mockRepositorioAtracciones.Verify(r => r.Agregar(nuevaAtraccion), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void EliminarAtraccion_AtraccionNoExiste_LanzaExcepcion()
    {
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);

        _gestorAtracciones.EliminarAtraccion(1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void EliminarAtraccion_ConEventoEspecialActivo_LanzaExcepcion()
    {
        var atraccion = CrearAtraccion();
        var atraccionesIncluidas = new List<Atraccion> { atraccion };
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);
        var eventoActivo = CrearEventoEspecial();
        eventoActivo.AgregarAtraccionesIncluidas(atraccionesIncluidas);
        var listaEventos = new List<EventoEspecial> { eventoActivo };

        _mockRepositorioEventosEspeciales
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(listaEventos);

        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Now);

        _gestorAtracciones.EliminarAtraccion(1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void EliminarAtraccion_ConVisitasActivas_LanzaExcepcion()
    {
        // CapacidadLibre < CapacidadMaxima => hay visitas activas
        var atraccion = CrearAtraccion();
        atraccion.OcuparCupo();

        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);

        var listaEventos = new List<EventoEspecial>();

        _mockRepositorioEventosEspeciales
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(listaEventos);

        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Now);

        _gestorAtracciones.EliminarAtraccion(1);
    }

    [TestMethod]
    public void EliminarAtraccion_HayEventosActivosQueNoIncluyenAtraccion_NoLanzaYElimina()
    {
        var atraccion = CrearAtraccion();
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);
        var fechaAhora = new DateTime(2026, 1, 1, 12, 0, 0);
        var eventoActivoSinAtraccion = CrearEventoEspecial(fecha: fechaAhora.AddHours(-3));
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(fechaAhora);
        var listaEventos = new List<EventoEspecial> { eventoActivoSinAtraccion };

        _mockRepositorioEventosEspeciales
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(listaEventos);

        _gestorAtracciones.EliminarAtraccion(1);

        _mockRepositorioAtracciones.Verify(r => r.Eliminar(atraccion), Times.Once);
    }

    [TestMethod]
    public void EliminarAtraccion_EventosIncluyenPeroNoEstanActivos_NoLanzaYElimina()
    {
        var atraccion = CrearAtraccion(); // sin visitas activas
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);

        var fechaAhora = new DateTime(2026, 1, 1, 12, 0, 0);
        var eventoNoActivo = CrearEventoEspecial(fecha: fechaAhora.AddHours(-10));

        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(fechaAhora);
        var atracciones = new List<Atraccion> { atraccion };
        eventoNoActivo.AgregarAtraccionesIncluidas(atracciones);

        var listaEventos = new List<EventoEspecial> { eventoNoActivo };

        _mockRepositorioEventosEspeciales
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(listaEventos);

        _gestorAtracciones.EliminarAtraccion(1);

        _mockRepositorioAtracciones.Verify(r => r.Eliminar(atraccion), Times.Once);
    }

    [TestMethod]
    public void EliminarAtraccion_SinEventosNiVisitas_EliminaAtraccion()
    {
        // CapacidadLibre == CapacidadMaxima => no hay visitas activas
        var atraccion = CrearAtraccion();

        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);

        var listaEventos = new List<EventoEspecial>();

        _mockRepositorioEventosEspeciales
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(listaEventos);

        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Now);

        _gestorAtracciones.EliminarAtraccion(1);

        _mockRepositorioAtracciones.Verify(r => r.Eliminar(atraccion), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void ModificarAtraccion_Null_LanzaExcepcion()
    {
        _gestorAtracciones.ModificarAtraccion(null);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void ModificarAtraccion_NombreRepetido_LanzaExcepcion()
    {
        var atraccion = CrearAtraccion();
        _mockRepositorioAtracciones
            .Setup(r => r.Existe(a => a.Nombre == atraccion.Nombre && a.Id != atraccion.Id))
            .Returns(true);

        _gestorAtracciones.ModificarAtraccion(atraccion);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void ModificarAtraccion_CapacidadNuevaMenorQueOcupados_LanzaExcepcion()
    {
        var original = CrearAtraccion(capacidadMaxima: 5);
        original.OcuparCupo();
        original.OcuparCupo();

        // 3 libres, 2 ocupados

        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(original);

        var modificada = CrearAtraccion(capacidadMaxima: 1);

        _mockRepositorioAtracciones
            .Setup(r => r.Existe(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(false);

        _gestorAtracciones.ModificarAtraccion(modificada);
    }

    [TestMethod]
    public void ModificarAtraccion_ConCapacidadNuevaValida_AjustaCapacidadLibre()
    {
        // original con 2 ocupados (CapacidadMaxima 5, CapacidadLibre 3)
        var original = CrearAtraccion();
        original.OcuparCupo();
        original.OcuparCupo();

        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(original);

        _mockRepositorioAtracciones
            .Setup(r => r.Existe(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(false);

        var modificada = CrearAtraccion(capacidadMaxima: 10);

        _gestorAtracciones.ModificarAtraccion(modificada);

        // ocupados = 2, nueva CapacidadMaxima = 10, CapacidadLibre debe ser 8
        Assert.AreEqual(8, original.CapacidadLibre);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void ModificarAtraccion_AtraccionNoExiste_LanzaExcepcion()
    {
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Throws(new ExcepcionDeNegocio("Entidad Atraccion no encontrada."));

        var modificada = CrearAtraccion();

        _mockRepositorioAtracciones
            .Setup(r => r.Existe(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(false);

        _gestorAtracciones.ModificarAtraccion(modificada);
    }

    [TestMethod]
    public void ModificarAtraccion_LlamaActualizarEnEntidadYRepositorio()
    {
        var original = CrearAtraccion();
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(original);

        _mockRepositorioAtracciones
            .Setup(r => r.Existe(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(false);

        var modificada = CrearAtraccion(nombre: "Nueva Montaña", edadMinima: 15, capacidadMaxima: 100, descripcion: "nueva desc");
        _gestorAtracciones.ModificarAtraccion(modificada);

        Assert.AreEqual("Nueva Montaña", original.Nombre);
        Assert.AreEqual(15, original.EdadMinima);
        Assert.AreEqual(100, original.CapacidadMaxima);
        Assert.AreEqual("nueva desc", original.Descripcion);

        _mockRepositorioAtracciones.Verify(r => r.Actualizar(original), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void AgregarIncidencia_IncidenciaNull_LanzaExcepcion()
    {
        _gestorAtracciones.AgregarIncidencia(null, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void AgregarIncidencia_AtraccionNoExiste_LanzaExcepcion()
    {
        var incidencia = CrearIncidencia();
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);
        _gestorAtracciones.AgregarIncidencia(incidencia, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void AgregarIncidencia_FechaPosteriorALaActual_LanzaExcepcion()
    {
        var fechaInvalida = new DateTime(2026, 1, 2);
        var incidencia = CrearIncidencia(fecha: fechaInvalida);
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(new DateTime(2026, 1, 1));
        _gestorAtracciones.AgregarIncidencia(incidencia, 1);
    }

    [TestMethod]
    public void AgregarIncidencia_FechaIgualOAnteriorALaActual_NoLanzaExcepcion()
    {
        var fechaActual = new DateTime(2026, 1, 1);
        var incidencia = CrearIncidencia(fecha: fechaActual); // Fecha == fechaActual, FechaFin == null
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(fechaActual);

        var atraccion = CrearAtraccion();
        _mockRepositorioAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(atraccion);

        _gestorAtracciones.AgregarIncidencia(incidencia, 1);
        Assert.IsTrue(atraccion.IncidenciasActivas.Contains(incidencia));
    }

    [TestMethod]
    public void AgregarIncidencia_IncidenciaConFechaFin_NoLanzaExcepcion()
    {
        var fechaActual = new DateTime(2026, 1, 1);
        var incidencia = new Incidencia("nombre", "desc", fechaActual.AddDays(1), fechaActual.AddDays(2)); // FechaFin != null
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(fechaActual);

        var atraccion = CrearAtraccion();
        _mockRepositorioAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(atraccion);

        _gestorAtracciones.AgregarIncidencia(incidencia, 1);
        Assert.IsTrue(atraccion.IncidenciasActivas.Contains(incidencia));
    }

    [TestMethod]
    public void AgregarIncidencia_Valida_AgregaYActualiza()
    {
        var incidencia = CrearIncidencia();
        var atraccion = CrearAtraccion();
        _mockRepositorioAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Now);

        _gestorAtracciones.AgregarIncidencia(incidencia, 1);

        Assert.IsTrue(atraccion.IncidenciasActivas.Contains(incidencia));
        _mockRepositorioAtracciones.Verify(r => r.Actualizar(atraccion), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void EliminarIncidencia_AtraccionNoExiste_LanzaExcepcion()
    {
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);

        _gestorAtracciones.EliminarIncidencia(1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void EliminarIncidencia_IncidenciaNoExiste_LanzaExcepcion()
    {
        var atraccion = CrearAtraccion();
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);

        _gestorAtracciones.EliminarIncidencia(99);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void EliminarIncidencia_IncidenciaTemporal_LanzaExcepcion()
    {
        var fechaIncidenciaTemporal = DateTime.Now.AddDays(1);
        var incidenciaTemporal = CrearIncidencia(fechaFin: fechaIncidenciaTemporal);
        var atraccion = CrearAtraccion();
        atraccion.AgregarIncidenciaActiva(incidenciaTemporal);

        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);

        _gestorAtracciones.EliminarIncidencia(1);
    }

    [TestMethod]
    public void EliminarIncidencia_Valida_EliminaYActualiza()
    {
        var incidencia = CrearIncidencia();
        var atraccion = CrearAtraccion();
        atraccion.AgregarIncidenciaActiva(incidencia);

        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);

        _gestorAtracciones.EliminarIncidencia(1);

        Assert.IsFalse(atraccion.IncidenciasActivas.Contains(incidencia));
        _mockRepositorioAtracciones.Verify(r => r.Actualizar(atraccion), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void ConsultarAforo_AtraccionNoExiste_LanzaExcepcion()
    {
        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns((Atraccion)null);

        _gestorAtracciones.ConsultarAforo(1);
    }

    [TestMethod]
    public void ConsultarAforo_DevuelveOcupadosYCapacidadLibre()
    {
        var atraccion = CrearAtraccion(capacidadMaxima: 10);
        atraccion.OcuparCupo();
        atraccion.OcuparCupo(); // 2 ocupados, 8 libre

        _mockRepositorioAtracciones
            .Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atraccion);

        var (ocupados, libres) = _gestorAtracciones.ConsultarAforo(1);

        Assert.AreEqual(2, ocupados);
        Assert.AreEqual(8, libres);
    }

    [TestMethod]
    public void ObtenerAtracciones_DevuelveTodasLasAtracciones()
    {
        var atracciones = new List<Atraccion>
        {
            CrearAtraccion(id: 1, nombre: "Montaña Rusa"),
            CrearAtraccion(id: 2, nombre: "Casa del Terror"),
            CrearAtraccion(id: 3, nombre: "Rueda de la Fortuna")
        };

        _mockRepositorioAtracciones
            .Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Atraccion, bool>>>()))
            .Returns(atracciones);

        var resultado = _gestorAtracciones.ObtenerAtracciones();

        Assert.AreEqual(3, resultado.Count);
        Assert.AreEqual("Montaña Rusa", resultado[0].Nombre);
        Assert.AreEqual("Casa del Terror", resultado[1].Nombre);
        Assert.AreEqual("Rueda de la Fortuna", resultado[2].Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void CrearMantenimientoPreventivo_MantenimientoNull_LanzaExcepcion()
    {
        _gestorAtracciones.CrearMantenimientoPreventivo(null, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void CrearMantenimientoPreventivo_FechaInicioNoFutura_Actual_LanzaExcepcion()
    {
        var fechaInvalida = DateTime.Today;
        var mantenimiento = CrearMantenimiento(fechaInicio: fechaInvalida);
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Today);
        _gestorAtracciones.CrearMantenimientoPreventivo(mantenimiento, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void CrearMantenimientoPreventivo_FechaInicioNoFutura_Pasada_LanzaExcepcion()
    {
        var fechaInvalida = DateTime.Today.AddDays(-1);
        var mantenimiento = CrearMantenimiento(fechaInicio: fechaInvalida);
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Today);
        _gestorAtracciones.CrearMantenimientoPreventivo(mantenimiento, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void CrearMantenimientoPreventivo_AtraccionNoExiste_LanzaExcepcion()
    {
        var mantenimiento = CrearMantenimiento();

        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Today);
        _mockRepositorioAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns((Atraccion)null);
        _gestorAtracciones.CrearMantenimientoPreventivo(mantenimiento, 1);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_CreaIncidenciaTemporalYAgrega()
    {
        var mantenimiento = CrearMantenimiento();

        var atraccion = CrearAtraccion();
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Today);
        _mockRepositorioAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(atraccion);
        _gestorAtracciones.CrearMantenimientoPreventivo(mantenimiento, atraccion.Id);

        var incidencia = atraccion.IncidenciasActivas.Last();
        Assert.AreEqual("Incidencia temporal", incidencia.Nombre);
        Assert.IsTrue(incidencia.Descripcion.Contains(mantenimiento.Descripcion));
        Assert.AreEqual(mantenimiento.FechaInicio, incidencia.Fecha);
        Assert.AreEqual(mantenimiento.FechaInicio.AddHours(mantenimiento.Duracion), incidencia.FechaFin);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_AgregaMantenimiento()
    {
        var mantenimiento = CrearMantenimiento();

        var atraccion = CrearAtraccion();
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Today);
        _mockRepositorioAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(atraccion);

        _gestorAtracciones.CrearMantenimientoPreventivo(mantenimiento, 1);

        _mockRepositorioMantenimientos.Verify(r => r.Agregar(mantenimiento), Times.Once);
    }

    [TestMethod]
    public void CrearMantenimientoPreventivo_DevuelveMantenimientoOk()
    {
        var mantenimiento = CrearMantenimiento();

        var atraccion = CrearAtraccion();
        _mockServicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(DateTime.Today);
        _mockRepositorioAtracciones.Setup(r => r.Obtener(It.IsAny<Expression<Func<Atraccion, bool>>>())).Returns(atraccion);

        var resultado = _gestorAtracciones.CrearMantenimientoPreventivo(mantenimiento, 1);

        Assert.AreEqual(mantenimiento.FechaInicio, resultado.FechaInicio);
        Assert.AreEqual(mantenimiento.Duracion, resultado.Duracion);
        Assert.AreEqual(mantenimiento.Descripcion, resultado.Descripcion);
    }
}
