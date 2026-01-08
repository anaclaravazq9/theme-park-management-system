using Dominio;
using Dominio.Enums;

namespace Tests.DominioTests;

[TestClass]
public class CanjeTests
{
    private Canje _canje = null!;
    private Recompensa _recompensa = null!;
    private Usuario _visitante = null!;
    private readonly DateTime _fechaCanjeValida = new DateTime(2023, 10, 5);
    private readonly DateTime _fechaNacimientoValida = new DateTime(1999, 4, 5);

    [TestInitialize]
    public void Setup()
    {
        _recompensa = new Recompensa("Recompensa de prueba", "Descripción de la recompensa de prueba", 100, 10,
            NivelMembresia.Premium);
        _visitante = Usuario.CrearVisitante("Juan", "Perez", "ana@martinez.com", "contra123$", _fechaNacimientoValida);
        _canje = new Canje(_fechaCanjeValida, _visitante, _recompensa);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaFechaCanje()
    {
        Assert.AreEqual(_fechaCanjeValida, _canje.FechaCanje);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaVisitante()
    {
        Assert.AreEqual(_visitante, _canje.Visitante);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaRecompensa()
    {
        Assert.AreEqual(_recompensa, _canje.Recompensa);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaCanje()
    {
        var canje = new Canje();
        Assert.IsNotNull(canje);
    }
}
