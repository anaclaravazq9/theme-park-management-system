using System.Linq.Expressions;
using Dominio;
using Dominio.Configuraciones;
using Dominio.Enums;
using Excepciones;
using IRepositorios;
using IServicios;
using Moq;
using Servicios;
using Servicios.Factories;

namespace Tests.ServiciosTests;

[TestClass]
public class ServicioPuntuacionTests
{
    private Mock<IRepositorio<ConfiguracionEstrategiaPuntuacion>>? _repoEstrategias;
    private Mock<IServicioFechaHora>? _servicioFechaHora;
    private Mock<IRepositorio<Visita>>? _repoVisitas;
    private Mock<IRepositorio<Usuario>>? _repoUsuarios;
    private readonly DateTime _fechaSistema = DateTime.Now.AddYears(3);
    private readonly string _directorioTemporal = Path.Combine(Path.GetTempPath(), "plugins_test_servicio");

    [TestInitialize]
    public void Setup()
    {
        _repoEstrategias = new Mock<IRepositorio<ConfiguracionEstrategiaPuntuacion>>();
        _servicioFechaHora = new Mock<IServicioFechaHora>();
        _repoVisitas = new Mock<IRepositorio<Visita>>();
        _repoUsuarios = new Mock<IRepositorio<Usuario>>();
        Directory.CreateDirectory(_directorioTemporal);
        EstrategiaPuntuacionFactory.ConfigurarRutaPlugins(_directorioTemporal);
    }

    private ServicioPuntuacion CrearServicio()
    {
        _servicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(_fechaSistema);
        return new ServicioPuntuacion(
            _repoEstrategias.Object,
            _repoVisitas.Object,
            _repoUsuarios.Object,
            _servicioFechaHora.Object);
    }

    [TestMethod]
    public void Constructor_InicializaServicio()
    {
        ConfigurarRepositorioEstrategias();
        var servicio = CrearServicio();
        Assert.IsNotNull(servicio);
    }

    [TestMethod]
    public void Constructor_SinEstrategiaActiva_CreaEstrategiaPorDefecto()
    {
        ConfigurarRepositorioEstrategias();
        var servicio = CrearServicio();
        _repoEstrategias.Verify(r => r.Agregar(It.Is<ConfiguracionEstrategiaPuntuacion>(
            c => c.NombreEstrategiaActiva == "Atracción" && c.FechaYHoraUltimoCambio == _fechaSistema)), Times.Once);
    }

    [TestMethod]
    public void Constructor_ConEstrategiaActiva_NoCreaNueva()
    {
        var configuracionInicial = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        ConfigurarRepositorioEstrategias([configuracionInicial]);
        var servicio = CrearServicio();
        _repoEstrategias.Verify(r => r.Agregar(It.IsAny<ConfiguracionEstrategiaPuntuacion>()), Times.Never);
    }

    [TestMethod]
    public void Constructor_ConEstrategiaActivaInexistente_SeteaEstrategiaPorDefecto()
    {
        var configuracionInicial = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        configuracionInicial.CambiarConfiguracionEstrategia("Inexistente", _fechaSistema);
        ConfigurarRepositorioEstrategias([configuracionInicial]);

        CrearServicio();

        Assert.AreEqual("Atracción", configuracionInicial.NombreEstrategiaActiva);
    }

    [TestMethod]
    public void ObtenerEstrategiaActiva_DevuelveTipoCorrecto()
    {
        var configuracionInicial = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        ConfigurarRepositorioEstrategias([configuracionInicial]);
        var servicio = CrearServicio();
        Assert.AreEqual("Atracción", servicio.ObtenerEstrategiasDisponibles(true).First());
    }

    [TestMethod]
    public void ObtenerEstrategiasDisponibles_DevuelveTodosLosTiposDeEstrategia()
    {
        var configuracionInicial = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        ConfigurarRepositorioEstrategias([configuracionInicial]);
        var servicio = CrearServicio();
        List<string> estrategias = servicio.ObtenerEstrategiasDisponibles(false);
        List<string> estrategiasEsperadas = ["Atracción", "Combo", "Evento"];
        CollectionAssert.AreEqual(estrategiasEsperadas, estrategias);
    }

    [TestMethod]
    public void CambiarEstrategiaActiva_AgregaNuevaEstrategia()
    {
        var configuracionInicial = new ConfiguracionEstrategiaPuntuacion(_fechaSistema.AddDays(-1));
        ConfigurarRepositorioEstrategias([configuracionInicial]);

        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>?>()))
            .Returns([]);
        _repoUsuarios!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>?>()))
            .Returns([]);

        var servicio = CrearServicio();

        servicio.CambiarEstrategiaActiva("Combo");

        _repoEstrategias.Verify(r => r.Actualizar(It.Is<ConfiguracionEstrategiaPuntuacion>(
            c => c.NombreEstrategiaActiva == "Combo" &&
                 c.FechaYHoraUltimoCambio == _fechaSistema)), Times.Once);
    }

    [TestMethod]
    public void ObtenerRanking_SinUsuariosConPuntos_DevuelveListaVacia()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion(_fechaSistema.AddDays(-1));
        ConfigurarRepositorioEstrategias([configuracion]);

        _repoUsuarios.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>?>()))
            .Returns([Usuario.CrearVisitante("Ana", "Pérez", "ana@gmail.com", "contra", DateTime.Today.AddYears(-20))]);

        var servicio = CrearServicio();

        var ranking = servicio.CalcularRanking();

        Assert.AreEqual(0, ranking.Count);
    }

    [TestMethod]
    public void ObtenerRanking_RetornaUsuariosConPuntosEnElDia()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion(_fechaSistema.AddDays(-1));
        ConfigurarRepositorioEstrategias([configuracion]);

        var visitantes = CrearUsuariosParaPuntos();

        _repoUsuarios.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>?>())).Returns(visitantes);

        var servicio = CrearServicio();

        var ranking = servicio.CalcularRanking();
        Assert.AreEqual(2, ranking.Count);
    }

    [TestMethod]
    public void ObtenerRanking_RetornaUsuariosOrdenados()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion(_fechaSistema.AddDays(-1));
        ConfigurarRepositorioEstrategias([configuracion]);

        var visitantes = CrearUsuariosParaPuntos();

        var usuario1 = visitantes[0];
        usuario1.AgregarRegistroPuntuacion(_fechaSistema, 100, "Atracción agua", "Atracción"); // ahora tiene más puntos

        _repoUsuarios.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>?>())).Returns(visitantes);

        var servicio = CrearServicio();

        var ranking = servicio.CalcularRanking();
        Assert.AreEqual(ranking.First().Email, usuario1.Email);
    }

    [TestMethod]
    public void Ranking_RetornaSoloPuntosDelDia()
    {
        ConfigurarRepositorioEstrategias();

        var visitantes = CrearUsuariosParaPuntos();

        var usuario = visitantes[0];
        var fechaAyer = _fechaSistema.AddDays(-1);
        usuario.AgregarRegistroPuntuacion(fechaAyer, 1000, "atracción montaña", "Atracción"); // puntos de ayer

        _repoUsuarios!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Usuario, bool>>?>()))
            .Returns([usuario]);

        var servicio = CrearServicio();

        var ranking = servicio.CalcularRanking();
        Assert.AreEqual(10, ranking.First(r => r.Email == usuario.Email).Puntos); // no se suman los puntos de ayer
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void AsignarPuntos_VisitaNoFinalizada_LanzaExcepcion()
    {
        ConfigurarRepositorioEstrategias();
        var usuario = Usuario.CrearVisitante("Ana", "Gomez", "ana@gmail.com", "contra", new DateTime(1999, 5, 5));
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 5, 10, string.Empty);
        var ticket = new TicketGeneral(_fechaSistema);
        var visitaNoFinalizada = new Visita(_fechaSistema, usuario, atraccion, ticket, false); // no finalizada
        var servicio = CrearServicio();
        servicio.AsignarPuntos(visitaNoFinalizada);
    }

    [TestMethod]
    public void AsignarPuntos_AsignaPuntosAlUsuarioDeLaVisita()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        ConfigurarRepositorioEstrategias([configuracion]);

        var usuario = Usuario.CrearVisitante("Ana", "Gomez", "ana@gmail.com", "contra", new DateTime(1999, 5, 5));
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 5, 10, string.Empty);
        var ticket = new TicketGeneral(_fechaSistema);
        var visita = new Visita(_fechaSistema.AddMinutes(-1), usuario, atraccion, ticket, false) { FechaYHoraEgreso = _fechaSistema };
        var visitaPrevia = new Visita(_fechaSistema.AddMinutes(-5), usuario, atraccion, ticket, false) { FechaYHoraEgreso = _fechaSistema.AddMinutes(-2) };

        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>?>())).Returns([visitaPrevia]);
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(usuario);

        var servicio = CrearServicio();
        servicio.AsignarPuntos(visita);

        Assert.AreEqual(10, usuario.ObtenerPuntosGanadosPorDia(_fechaSistema)); // puntos por atracción montaña rusa
    }

    [TestMethod]
    public void AsignarPuntos_RegistraConFechaCorrectaEnHistorial()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        ConfigurarRepositorioEstrategias([configuracion]);

        var usuario = Usuario.CrearVisitante("Ana", "Gomez", "ana@gmail.com", "contra", new DateTime(1999, 5, 5));
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 5, 10, string.Empty);
        var ticket = new TicketGeneral(_fechaSistema);
        var visita = new Visita(_fechaSistema.AddMinutes(-1), usuario, atraccion, ticket, false) { FechaYHoraEgreso = _fechaSistema };
        var visitaPrevia = new Visita(_fechaSistema.AddMinutes(-5), usuario, atraccion, ticket, false) { FechaYHoraEgreso = _fechaSistema.AddMinutes(-2) };

        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>?>())).Returns([visitaPrevia]);
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(usuario);

        var servicio = CrearServicio();
        servicio.AsignarPuntos(visita);

        Assert.AreEqual(_fechaSistema, usuario.HistorialPuntuacion.Last().Fecha);
    }

    [TestMethod]
    public void AsignarPuntos_RegistraConEstrategiaCorrectaEnHistorial()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        ConfigurarRepositorioEstrategias([configuracion]);

        var usuario = Usuario.CrearVisitante("Ana", "Gomez", "ana@gmail.com", "contra", new DateTime(1999, 5, 5));
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 5, 10, string.Empty);
        var ticket = new TicketGeneral(_fechaSistema);
        var visita = new Visita(_fechaSistema.AddMinutes(-1), usuario, atraccion, ticket, false) { FechaYHoraEgreso = _fechaSistema };
        var visitaPrevia = new Visita(_fechaSistema.AddMinutes(-5), usuario, atraccion, ticket, false) { FechaYHoraEgreso = _fechaSistema.AddMinutes(-2) };

        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>?>())).Returns([visitaPrevia]);
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(usuario);

        var servicio = CrearServicio();
        servicio.AsignarPuntos(visita);

        Assert.AreEqual("Atracción", usuario.HistorialPuntuacion.Last().EstrategiaActiva);
    }

    [TestMethod]
    public void AsignarPuntos_RegistraConOrigenCorrectoEnHistorial()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion(_fechaSistema);
        ConfigurarRepositorioEstrategias([configuracion]);

        var usuario = Usuario.CrearVisitante("Ana", "Gomez", "ana@gmail.com", "contra", new DateTime(1999, 5, 5));
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 5, 10, string.Empty);
        var ticket = new TicketGeneral(_fechaSistema);
        var visita =
            new Visita(_fechaSistema.AddMinutes(-1), usuario, atraccion, ticket, true)
            {
                FechaYHoraEgreso = _fechaSistema
            };
        var visitaPrevia =
            new Visita(_fechaSistema.AddMinutes(-5), usuario, atraccion, ticket, false)
            {
                FechaYHoraEgreso = _fechaSistema.AddMinutes(-2)
            };

        _repoVisitas!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<Visita, bool>>?>())).Returns([visitaPrevia]);
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(usuario);

        var servicio = CrearServicio();
        servicio.AsignarPuntos(visita);

        Assert.AreEqual("Atracción: Montaña Rusa (Durante evento especial)", usuario.HistorialPuntuacion.Last().Origen);
    }

    private void ConfigurarRepositorioEstrategias(List<ConfiguracionEstrategiaPuntuacion>? inicial = null)
    {
        var estrategias = inicial ?? [];
        _repoEstrategias!.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<ConfiguracionEstrategiaPuntuacion, bool>>?>()))
            .Returns(estrategias);
        _repoEstrategias.Setup(r => r.Agregar(It.IsAny<ConfiguracionEstrategiaPuntuacion>()))
            .Callback<ConfiguracionEstrategiaPuntuacion>(estrategias.Add);
    }

    private List<Usuario> CrearUsuariosParaPuntos()
    {
        var usuario1 = Usuario.CrearVisitante("Ana", "Gomez", "ana@gmail.com", "pass", new DateTime(1999, 5, 5));
        usuario1.Id = 1;
        var usuario2 = Usuario.CrearVisitante("Juan", "Perez", "juan@gmail.com", "pass", new DateTime(1999, 5, 5));
        usuario2.Id = 2;
        usuario1.AgregarRegistroPuntuacion(_fechaSistema, 10, "atracción montaña", "Atracción");
        usuario2.AgregarRegistroPuntuacion(_fechaSistema, 5, "atracción montaña", "Atracción");

        var usuarios = new List<Usuario> { usuario1, usuario2 };
        return usuarios;
    }
}
