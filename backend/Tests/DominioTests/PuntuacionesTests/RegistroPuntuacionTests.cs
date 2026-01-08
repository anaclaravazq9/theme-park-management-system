using Dominio.Puntuaciones;
using Excepciones;

namespace Tests.DominioTests.PuntuacionesTests;

[TestClass]
public class RegistroPuntuacionTests
{
    [TestMethod]
    public void Constructor_Inicializa_Registro_ConPuntos()
    {
        var registro = new RegistroPuntuacion(DateTime.Today, 10, "canje", "Atracción");
        Assert.AreEqual(10, registro.Puntos);
    }

    [TestMethod]
    public void Constructor_Inicializa_Registro_ConFecha()
    {
        var registro = new RegistroPuntuacion(DateTime.Today, 10, "canje", "Atracción");
        Assert.AreEqual(DateTime.Today, registro.Fecha);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_NoInicializa_Registro_ConFechaDefault()
    {
        new RegistroPuntuacion(default, 10, "canje", "Atracción");
    }

    [TestMethod]
    public void Constructor_Inicializa_Registro_ConOrigen()
    {
        var registro = new RegistroPuntuacion(DateTime.Today, 10, "canje", "Atracción");
        Assert.AreEqual("canje", registro.Origen);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_NoInicializa_Registro_ConOrigenVacio()
    {
        new RegistroPuntuacion(DateTime.Today, 10, string.Empty, "Atracción");
    }

    [TestMethod]
    public void Constructor_Inicializa_Registro_ConEstrategia()
    {
        var registro = new RegistroPuntuacion(DateTime.Today, 10, "canje", "Atracción");
        Assert.AreEqual("Atracción", registro.EstrategiaActiva);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_NoInicializa_Registro_ConTipoEstrategiaVacio()
    {
        new RegistroPuntuacion(DateTime.Today, 10, "canje", string.Empty);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaPuntosEnCero()
    {
        var registro = new RegistroPuntuacion();
        Assert.AreEqual(0, registro.Puntos);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaFechaEnMinValue()
    {
        var registro = new RegistroPuntuacion();
        Assert.AreEqual(DateTime.MinValue, registro.Fecha);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaOrigenVacio()
    {
        var registro = new RegistroPuntuacion();
        Assert.AreEqual(string.Empty, registro.Origen);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaEstrategiaVacia()
    {
        var registro = new RegistroPuntuacion();
        Assert.AreEqual(string.Empty, registro.EstrategiaActiva);
    }
}
