using Dominio;
using Dominio.Enums;
using IRepositorios;
using Microsoft.Data.Sqlite;
using Repositorios;
using Repositorios.Contexto;
using Tests.RepositoriosTests.Contexto;

namespace Tests.RepositoriosTests;

[TestClass]
public class RepositorioAtraccionesTests
{
    private SqliteConnection? _connection;
    private ParqueContext? _contexto;
    private IRepositorio<Atraccion>? _repo;
    private readonly Atraccion _atraccion = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 5, 100, "Una montaña rusa divertida con forma de gusano.") { Id = 1 };
    private readonly Incidencia _incidenciaValida = new Incidencia("Incidencia", "Incidencia", DateTime.Today, null) { Id = 1 };

    [TestInitialize]
    public void Setup()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection);
        _repo = new RepositorioAtracciones(_contexto);

        _atraccion.AgregarIncidenciaActiva(_incidenciaValida);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _contexto.Database.EnsureDeleted();
        _connection.Close();
    }

    [TestMethod]
    public void Constructor_InicializaRepositorio()
    {
        Assert.IsNotNull(_repo);
    }

    [TestMethod]
    public void ObtenerAtraccion_Existente_RetornaAtraccion()
    {
        _repo!.Agregar(_atraccion);
        ReiniciarContexto();

        var atraccionObtenida = _repo.Obtener(a => a.Id == _atraccion.Id);

        Assert.AreEqual(_atraccion.Id, atraccionObtenida!.Id);
    }

    [TestMethod]
    public void ObtenerAtraccion_ConIncidencia_RetornaIncidenciaDeAtraccion()
    {
        _repo!.Agregar(_atraccion);
        ReiniciarContexto();

        var atraccionObtenida = _repo.Obtener(a => a.Id == _atraccion.Id);
        var incidenciaObtenida = atraccionObtenida?.IncidenciasActivas.First();

        Assert.AreEqual(_incidenciaValida.Id, incidenciaObtenida!.Id);
    }

    [TestMethod]
    public void ObtenerTodasLasAtracciones_RetornaTodasLasAtracciones()
    {
        var otraAtraccion =
            new Atraccion("Noche de princesas", TipoDeAtraccion.Espectaculo, 10, 100, string.Empty);
        _repo.Agregar(_atraccion);
        _repo.Agregar(otraAtraccion);

        ReiniciarContexto();

        var atracciones = _repo.ObtenerTodos();

        Assert.AreEqual(2, atracciones.Count);
    }

    [TestMethod]
    public void ObtenerTodasLasAtracciones_ConPredicado_RetornaAtraccionesQueCumplen()
    {
        var otraAtraccion =
            new Atraccion("Noche de princesas", TipoDeAtraccion.Espectaculo, 10, 100, string.Empty);
        _repo.Agregar(_atraccion);
        _repo.Agregar(otraAtraccion);

        ReiniciarContexto();

        var atracciones = _repo.ObtenerTodos(a => a.Nombre == "Noche de princesas");

        Assert.AreEqual(1, atracciones.Count);
    }

    [TestMethod]
    public void ObtenerTodasLasAtracciones_SiTieneIncidencias_RetornaConIncidencia()
    {
        var otraAtraccion =
            new Atraccion("Noche de princesas", TipoDeAtraccion.Espectaculo, 10, 100, string.Empty);
        _repo.Agregar(_atraccion);
        _repo.Agregar(otraAtraccion);

        ReiniciarContexto();

        var atracciones = _repo.ObtenerTodos();
        var atraccionObtenida = atracciones.First();

        Assert.AreEqual(_incidenciaValida.Id, atraccionObtenida.IncidenciasActivas.First().Id);
    }

    private void ReiniciarContexto()
    {
        // Reiniciar el contexto para simular BDD real
        _contexto.Dispose();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection!);
        _repo = new RepositorioAtracciones(_contexto);
    }
}
