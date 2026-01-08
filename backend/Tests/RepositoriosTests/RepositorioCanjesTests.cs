using Dominio;
using Dominio.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Repositorios;
using Repositorios.Contexto;
using Tests.RepositoriosTests.Contexto;

namespace Tests.RepositoriosTests;

[TestClass]
public class RepositorioCanjesTests
{
    private SqliteConnection? _conexion;
    private DbContextOptions<ParqueContext>? _opciones;
    private ParqueContext? _contexto;
    private RepositorioCanjes? _repositorio;
    private Recompensa? _recompensa;
    private Usuario? _visitante;
    private Canje? _canje1;
    private Canje? _canje2;

    [TestInitialize]
    public void Setup()
    {
        _conexion = new SqliteConnection("Filename=:memory:");
        _conexion.Open();

        _opciones = new DbContextOptionsBuilder<ParqueContext>()
            .UseSqlite(_conexion)
            .Options;

        _contexto = new ParqueContext(_opciones);
        _contexto.Database.EnsureCreated();

        _repositorio = new RepositorioCanjes(_contexto);

        _recompensa = new Recompensa("Gorra oficial", "Gorra negra con logo", 100, 5, NivelMembresia.Estandar);

        _visitante = new Usuario("Ana", "Vazquez", "ana@ort.edu.uy", "1234", [TipoRol.Visitante], new DateTime(2005, 12, 3), NivelMembresia.Estandar);

        _canje1 = new Canje(new DateTime(2025, 10, 27), _visitante, _recompensa);
        _canje2 = new Canje(new DateTime(2025, 10, 28), _visitante, _recompensa);
    }

    [TestMethod]
    public void ObtenerTodos_SinPredicado_DevuelveCanjesConRelaciones()
    {
        _repositorio.Agregar(_canje1!);
        _repositorio.Agregar(_canje2!);

        ReiniciarContexto();

        var canjes = _repositorio.ObtenerTodos();

        Assert.AreEqual(2, canjes.Count);
    }

    [TestMethod]
    public void ObtenerTodaos_ConPredicado_RetornaCanjesQueCumplen()
    {
        _repositorio.Agregar(_canje1!);
        _repositorio.Agregar(_canje2!);

        ReiniciarContexto();

        var canjes = _repositorio.ObtenerTodos(c => c.FechaCanje == new DateTime(2025, 10, 28));

        Assert.AreEqual(1, canjes.Count);
    }

    private void ReiniciarContexto()
    {
        // Reiniciar el contexto para simular BDD real
        _contexto.Dispose();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_conexion!);
        _repositorio = new RepositorioCanjes(_contexto);
    }
}
