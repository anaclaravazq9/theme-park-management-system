using Dominio;
using Dominio.Enums;
using IRepositorios;
using Microsoft.Data.Sqlite;
using Repositorios;
using Repositorios.Contexto;
using Tests.RepositoriosTests.Contexto;

namespace Tests.RepositoriosTests;

[TestClass]
public class RepositorioEventosEspecialesTests
{
    private SqliteConnection? _connection;
    private ParqueContext? _contexto;
    private IRepositorio<EventoEspecial>? _repo;
    private readonly EventoEspecial _evento = new EventoEspecial("Noche de churros", DateTime.Today.AddDays(1), 1, 10) { Id = 1 };
    private readonly Atraccion _atraccionValida = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 5, 100, "Una montaña rusa divertida con forma de gusano.") { Id = 1 };
    private readonly Incidencia _incidenciaValida = new Incidencia("Incidencia", "Incidencia", DateTime.Today, null) { Id = 1 };

    [TestInitialize]
    public void Setup()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection);
        _repo = new RepositorioEventosEspeciales(_contexto);

        _evento.AtraccionesIncluidas = [_atraccionValida];
        _atraccionValida.AgregarIncidenciaActiva(_incidenciaValida);
    }

    [TestMethod]
    public void Constructor_InicializaRepositorioCorrectamente()
    {
        Assert.IsNotNull(_repo);
    }

    [TestMethod]
    public void ObtenerEvento_Existente_RetornaEvento()
    {
        _repo.Agregar(_evento!);
        ReiniciarContexto();

        var obtenido = _repo.Obtener(e => e.Id == _evento.Id);

        Assert.AreEqual(_evento.Id, obtenido.Id);
    }

    [TestMethod]
    public void ObtenerEvento_ConAtraccion_RetornaEventoConAtraccion()
    {
        _repo!.Agregar(_evento);
        ReiniciarContexto();

        var eventoObtenido = _repo.Obtener(e => e.Id == _evento.Id);
        var atraccionObtenida = eventoObtenido.AtraccionesIncluidas.First();

        Assert.AreEqual(_atraccionValida.Id, atraccionObtenida!.Id);
    }

    [TestMethod]
    public void ObtenerEvento_ConAtraccionConIncidencias_RetornaIncidenciasDeLaAtraccionDelEvento()
    {
        _repo!.Agregar(_evento);
        ReiniciarContexto();

        var eventoObtenido = _repo.Obtener(e => e.Id == _evento.Id);
        var atraccionObtenida = eventoObtenido.AtraccionesIncluidas.First();
        var incidenciaObtenida = atraccionObtenida.IncidenciasActivas.First();

        Assert.AreEqual(_incidenciaValida.Id, incidenciaObtenida!.Id);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaEventos()
    {
        var otroEvento = new EventoEspecial("Noche de popcorn", DateTime.Today.AddDays(2), 1, 15) { Id = 2 };
        _repo!.Agregar(_evento);
        _repo.Agregar(otroEvento);
        ReiniciarContexto();

        var eventos = _repo.ObtenerTodos();

        Assert.AreEqual(2, eventos.Count);
    }

    [TestMethod]
    public void ObtenerTodos_ConPredicado_RetornaEventosQueCumplen()
    {
        var otroEvento = new EventoEspecial("Noche de popcorn", DateTime.Today.AddDays(2), 1, 15) { Id = 2 };
        _repo!.Agregar(_evento);
        _repo.Agregar(otroEvento);
        ReiniciarContexto();

        var eventos = _repo.ObtenerTodos(e => e.Nombre == "Noche de churros");

        Assert.AreEqual(1, eventos.Count);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaEventosConAtracciones()
    {
        var otroEvento = new EventoEspecial("Noche de popcorn", DateTime.Today.AddDays(2), 1, 15) { Id = 2 };
        _repo!.Agregar(_evento);
        _repo.Agregar(otroEvento);
        ReiniciarContexto();

        var eventoObtenido = _repo.ObtenerTodos().First();

        Assert.AreEqual(_atraccionValida.Id, eventoObtenido.AtraccionesIncluidas.First().Id);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaEventosConIncidenciasDeAtraccionesIncluidas()
    {
        _repo!.Agregar(_evento);
        ReiniciarContexto();

        var eventoObtenido = _repo.ObtenerTodos().First();
        var atraccionIncluida = eventoObtenido.AtraccionesIncluidas.First();
        var incidenciaObtenida = atraccionIncluida.IncidenciasActivas.First();

        Assert.AreEqual(_incidenciaValida.Id, incidenciaObtenida.Id);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _contexto.Database.EnsureDeleted();
        _connection.Close();
    }

    private void ReiniciarContexto()
    {
        // Reiniciar el contexto para simular BDD real
        _contexto.Dispose();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection!);
        _repo = new RepositorioEventosEspeciales(_contexto);
    }
}
