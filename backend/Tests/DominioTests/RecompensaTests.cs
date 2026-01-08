using Dominio;
using Dominio.Enums;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class RecompensaTests
{
    private Recompensa _recompensa = null!;
    private string _nombreValido = null!;
    private string _descripcionValida = null!;
    private int _costoEnPuntosValido;
    private int _cantidadDisponibleValida;
    private NivelMembresia? _nivelDeMembresiaRequeridoValido = null;

    [TestInitialize]
    public void Setup()
    {
        _nombreValido = "Recompensa de prueba";
        _descripcionValida = "Descripción de la recompensa de prueba";
        _costoEnPuntosValido = 100;
        _cantidadDisponibleValida = 10;
        _nivelDeMembresiaRequeridoValido = NivelMembresia.Premium;

        _recompensa = new Recompensa(
            _nombreValido,
            _descripcionValida,
            _costoEnPuntosValido,
            _cantidadDisponibleValida,
            _nivelDeMembresiaRequeridoValido);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaNombre()
    {
        Assert.AreEqual(_nombreValido, _recompensa.Nombre);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaDescripcion()
    {
        Assert.AreEqual(_descripcionValida, _recompensa.Descripcion);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaCostoEnPuntos()
    {
        Assert.AreEqual(_costoEnPuntosValido, _recompensa.CostoPuntos);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaCantidadDisponible()
    {
        Assert.AreEqual(_cantidadDisponibleValida, _recompensa.CantidadDisponible);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaNivelMembresia()
    {
        Assert.AreEqual(_nivelDeMembresiaRequeridoValido, _recompensa.NivelMembresiaRequerido);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaCostoEnPuntosMayorA0()
    {
        var costoEnPuntosInvalido = -1;
        _recompensa = new Recompensa(_nombreValido, _descripcionValida, costoEnPuntosInvalido, _cantidadDisponibleValida, _nivelDeMembresiaRequeridoValido);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaCantidadDisponibleMayorA0()
    {
        var cantDisponibleInvalida = -1;
        _recompensa = new Recompensa(_nombreValido, _descripcionValida, _costoEnPuntosValido, cantDisponibleInvalida, _nivelDeMembresiaRequeridoValido);
    }

    [TestMethod]
    public void DecrementarCantDisponible_DecrementaCorrectamente()
    {
        var cantidadInicial = _recompensa.CantidadDisponible;
        _recompensa.DecrementarCantidadDisponible();
        Assert.AreEqual(cantidadInicial - 1, _recompensa.CantidadDisponible);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void DecrementarCantDisponible_DaExcepcionSiEsCero()
    {
        _recompensa = new Recompensa(_nombreValido, _descripcionValida, _costoEnPuntosValido, 0, _nivelDeMembresiaRequeridoValido);
        _recompensa.DecrementarCantidadDisponible();
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaNombreNoNuloNiVacio()
    {
        var nombreInvalido = string.Empty;
        _recompensa = new Recompensa(nombreInvalido, _descripcionValida, _costoEnPuntosValido, _cantidadDisponibleValida, _nivelDeMembresiaRequeridoValido);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaDescripcionNoNulaNiVacia()
    {
        var descripcionInvalida = string.Empty;
        _recompensa = new Recompensa(_nombreValido, descripcionInvalida, _costoEnPuntosValido, _cantidadDisponibleValida, _nivelDeMembresiaRequeridoValido);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaRecompensa()
    {
        var recompensa = new Recompensa();
        Assert.IsNotNull(recompensa);
    }
}
