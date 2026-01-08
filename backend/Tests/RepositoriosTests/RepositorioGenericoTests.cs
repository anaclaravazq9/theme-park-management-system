using IRepositorios;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Repositorios;

namespace Tests.RepositoriosTests;

// Tests
[TestClass]
public class RepositorioGenericoTests
{
    private SqliteConnection? _connection;
    private TestDbContext? _context;
    private IRepositorio<TestEntity>? _repo;

    [TestInitialize]
    public void Setup()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new TestDbContext(options);
        _context.Database.EnsureCreated();
        _repo = new Repositorio<TestEntity>(_context!);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _connection.Close();
    }

    [TestMethod]
    public void Constructor_InicializaRepositorioCorrectamente()
    {
        Assert.IsNotNull(_repo);
    }

    [TestMethod]
    public void Agregar_AgregaEntidadARepo()
    {
        var entidad = new TestEntity { Id = Guid.NewGuid(), Nombre = "Test1" };

        _repo.Agregar(entidad);

        Assert.AreEqual(1, _context.TestEntities.Count());
        Assert.AreEqual("Test1", _context.TestEntities.First().Nombre);
    }

    [TestMethod]
    public void Existe_RetornaVerdadero_SiEntidadExiste()
    {
        var entidad = new TestEntity { Id = Guid.NewGuid(), Nombre = "Test1" };
        _repo.Agregar(entidad);

        var existe = _repo.Existe(e => e.Nombre == "Test1");

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void Existe_RetornaFalse_SiEntidadNoExiste()
    {
        var entidad = new TestEntity { Id = Guid.NewGuid(), Nombre = "Test1" };
        _repo.Agregar(entidad);

        var existe = _repo.Existe(e => e.Nombre == "Test2");

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void Obtener_RetornaEntidad_SiExiste()
    {
        var entidad = new TestEntity { Id = Guid.NewGuid(), Nombre = "Test2" };
        _repo.Agregar(entidad);

        var obtenida = _repo.Obtener(e => e.Nombre == "Test2");

        Assert.IsNotNull(obtenida);
        Assert.AreEqual(entidad.Id, obtenida.Id);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaTodos_SiNoHayPredicado()
    {
        _repo.Agregar(new TestEntity { Id = Guid.NewGuid(), Nombre = "Test1" });
        _repo.Agregar(new TestEntity { Id = Guid.NewGuid(), Nombre = "Test2" });

        var obtenidas = _repo.ObtenerTodos();

        Assert.AreEqual(2, obtenidas.Count);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaLosQueCumplenPredicado_SiHayPredicado()
    {
        _repo.Agregar(new TestEntity { Id = Guid.NewGuid(), Nombre = "Test1" });
        _repo.Agregar(new TestEntity { Id = Guid.NewGuid(), Nombre = "Test2" });
        _repo.Agregar(new TestEntity { Id = Guid.NewGuid(), Nombre = "Otra" });

        var obtenidas = _repo.ObtenerTodos(e => e.Nombre.StartsWith("Test"));

        Assert.AreEqual(2, obtenidas.Count);
    }

    [TestMethod]
    public void Eliminar_EliminaEntidad()
    {
        var entidad = new TestEntity { Id = Guid.NewGuid(), Nombre = "Test1" };
        _repo.Agregar(entidad);

        _repo.Eliminar(entidad);

        Assert.AreEqual(0, _context.TestEntities.Count());
    }

    [TestMethod]
    public void Actualizar_ModificaEntidad()
    {
        var entity = new TestEntity { Id = Guid.NewGuid(), Nombre = "Test1" };
        _repo.Agregar(entity);

        entity.Nombre = "Nombre nuevo";
        _repo.Actualizar(entity);

        var actualizada = _repo.Obtener(e => e.Id == entity.Id);
        Assert.AreEqual("Nombre nuevo", actualizada.Nombre);
    }
}
