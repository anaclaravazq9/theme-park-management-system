using Dominio;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class MantenimientoPreventivoTests
{
    private DateTime _fechaInicioValida;
    private string _descripcionValida = null!;
    private int _duracionValida;

    [TestInitialize]
    public void Setup()
    {
        _fechaInicioValida = DateTime.Now;
        _duracionValida = 2;
        _descripcionValida = "Descripción válida";
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaMantenimientoPreventivo()
    {
        var mantenimiento = new MantenimientoPreventivo();
        Assert.IsNotNull(mantenimiento);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaDescripcionVacia()
    {
        var mantenimiento = new MantenimientoPreventivo();
        Assert.AreEqual(string.Empty, mantenimiento.Descripcion);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaFechaNoDefault()
    {
        var fechaDefault = (DateTime)default;
        _ = new MantenimientoPreventivo(fechaDefault, _duracionValida, _descripcionValida);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaDescripcion()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        Assert.AreEqual(_descripcionValida, mantenimiento.Descripcion);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaFecha()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        Assert.AreEqual(_fechaInicioValida, mantenimiento.FechaInicio);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaDescripcionNoVacia()
    {
        var descripcionInvalida = string.Empty;
        _ = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, descripcionInvalida);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaDuracionCorrectamente()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        Assert.AreEqual(_duracionValida, mantenimiento.Duracion);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaDuracionNoNegativa()
    {
        var duracionInvalida = -2;
        _ = new MantenimientoPreventivo(_fechaInicioValida, duracionInvalida, _descripcionValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaDuracionMayorQueCero()
    {
        var duracionInvalida = 0;
        _ = new MantenimientoPreventivo(_fechaInicioValida, duracionInvalida, _descripcionValida);
    }

    [TestMethod]
    public void EstaEnCurso_DevuelveTrueSiLaFechaActualEstaDentroDelRango()
    {
        var fechaActual = DateTime.Now;
        var fechaInicio = DateTime.Now.AddHours(-1);
        var mantenimiento = new MantenimientoPreventivo(fechaInicio, _duracionValida, _descripcionValida);

        Assert.IsTrue(mantenimiento.EstaEnCurso(fechaActual));
    }

    [TestMethod]
    public void EstaEnCurso_DevuelveFalseSiLaFechaActualEsAntesDelRango()
    {
        var fechaActual = DateTime.Now;
        var fechaInicio = DateTime.Now.AddHours(1);
        var mantenimiento = new MantenimientoPreventivo(fechaInicio, _duracionValida, _descripcionValida);

        Assert.IsFalse(mantenimiento.EstaEnCurso(fechaActual));
    }

    [TestMethod]
    public void EstaEnCurso_DevuelveFalseSiLaFechaActualEsDespuesDelRango()
    {
        var fechaActual = DateTime.Now;
        var fechaInicio = DateTime.Now.AddHours(-3);
        var mantenimiento = new MantenimientoPreventivo(fechaInicio, _duracionValida, _descripcionValida);

        Assert.IsFalse(mantenimiento.EstaEnCurso(fechaActual));
    }

    [TestMethod]
    public void EstaEnCurso_DevuelveTrueSiLaFechaActualEsIgualAlInicioDelRango()
    {
        var fechaInicio = DateTime.Now;
        var mantenimiento = new MantenimientoPreventivo(fechaInicio, _duracionValida, _descripcionValida);

        Assert.IsTrue(mantenimiento.EstaEnCurso(fechaInicio));
    }

    [TestMethod]
    public void EstaEnCurso_DevuelveTrueSiLaFechaActualEsIgualAlFinalDelRango()
    {
        var fechaInicio = DateTime.Now.AddHours(-2);
        var fechaFinal = fechaInicio.AddHours(2);
        var mantenimiento = new MantenimientoPreventivo(fechaInicio, _duracionValida, _descripcionValida);

        Assert.IsTrue(mantenimiento.EstaEnCurso(fechaFinal));
    }

    [TestMethod]
    public void ObtenerFechaFin_RetornaFechaInicioMasDuracion()
    {
        var fechaInicio = new DateTime(2025, 1, 1, 8, 0, 0);
        var duracion = 5; // horas
        var mantenimiento = new MantenimientoPreventivo(fechaInicio, duracion, _descripcionValida);

        var expected = fechaInicio.AddHours(duracion);
        var actual = mantenimiento.ObtenerFechaFin();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Equals_RetornaTrueSiLosIdsSonIguales()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        mantenimiento.Id = 1;
        var sonIguales = mantenimiento.Equals(mantenimiento);
        Assert.IsTrue(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiLosIdsSonDiferentes()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        mantenimiento.Id = 1;
        var otroMantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        otroMantenimiento.Id = 2;
        var sonIguales = mantenimiento.Equals(otroMantenimiento);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiElOtroObjetoEsNulo()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        var sonIguales = mantenimiento.Equals(null);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiUnObjetoNoEsMantenimientoPreventivo()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        var otro = 0;
        var sonIguales = mantenimiento.Equals(otro);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoTrue()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        mantenimiento.Id = 1;
        var otroMantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        otroMantenimiento.Id = 1;
        Assert.AreEqual(mantenimiento.GetHashCode(), otroMantenimiento.GetHashCode());
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoFalse()
    {
        var mantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        mantenimiento.Id = 1;
        var otroMantenimiento = new MantenimientoPreventivo(_fechaInicioValida, _duracionValida, _descripcionValida);
        otroMantenimiento.Id = 2;
        Assert.AreNotEqual(mantenimiento.GetHashCode(), otroMantenimiento.GetHashCode());
    }
}
