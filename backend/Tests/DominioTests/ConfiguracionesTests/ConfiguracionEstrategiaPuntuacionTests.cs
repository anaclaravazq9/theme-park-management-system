using Dominio.Configuraciones;
using Excepciones;

namespace Tests.DominioTests.ConfiguracionesTests;

[TestClass]
public class ConfiguracionEstrategiaPuntuacionTests
{
    private ConfiguracionEstrategiaPuntuacion? _configuracion;

    [TestInitialize]
    public void Setup()
    {
        _configuracion = new ConfiguracionEstrategiaPuntuacion(DateTime.Now);
    }

    [TestMethod]
    public void Constructor_InicializaConfiguracionEstrategiaPuntuacion_Correctamente()
    {
        Assert.IsNotNull(_configuracion);
    }

    [TestMethod]
    public void Constructor_InicializaNombreEstrategiaPorDefecto()
    {
        Assert.AreEqual("Atracción", _configuracion.NombreEstrategiaActiva);
    }

    [TestMethod]
    public void Constructor_InicializaFechaDeConfiguracionDeEstrategia()
    {
        DateTime fechaActual = DateTime.Now;
        DateTime fechaCambioEstrategia = _configuracion.FechaYHoraUltimoCambio;
        Assert.IsTrue((fechaActual - fechaCambioEstrategia).TotalSeconds < 1); // tolerancia de 1 segundo
    }

    [TestMethod]
    public void SePuedeAsignarId()
    {
        _configuracion.Id = 10;
        Assert.AreEqual(10, _configuracion.Id);
    }

    [TestMethod]
    public void CambiarConfiguracionEstrategia_ActualizaNombreEstrategia()
    {
        var nuevaEstrategia = "Combo";
        _configuracion.CambiarConfiguracionEstrategia(nuevaEstrategia, DateTime.Now);
        Assert.AreEqual(nuevaEstrategia, _configuracion.NombreEstrategiaActiva);
    }

    [TestMethod]
    public void CambiarConfiguracionEstrategia_ActualizaFechaCambio()
    {
        var nuevaEstrategia = "Combo";
        var nuevaFecha = DateTime.Today.AddYears(1);
        _configuracion.CambiarConfiguracionEstrategia(nuevaEstrategia, nuevaFecha);
        Assert.AreEqual(nuevaFecha, _configuracion.FechaYHoraUltimoCambio);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void CambiarConfiguracionEstrategia_MismoNombre_LanzaExcepcion()
    {
        _configuracion.CambiarConfiguracionEstrategia(_configuracion.NombreEstrategiaActiva, DateTime.Now);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void CambiarConfiguracionEstrategia_DaError_ConFechaAnteriorALaDeConfiguracionActual()
    {
        _configuracion.CambiarConfiguracionEstrategia("Combo", DateTime.Today.AddYears(3));
        _configuracion.CambiarConfiguracionEstrategia("Atracción", DateTime.Today.AddYears(1));
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaConfiguracionEstrategiaPuntuacion()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion();
        Assert.IsNotNull(configuracion);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaConfiguracionEstrategiaPuntuacion_ConNombrePorDefecto()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion();
        Assert.AreEqual("Atracción", configuracion.NombreEstrategiaActiva);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaConfiguracionEstrategiaPuntuacion_ConFechaPorDefecto()
    {
        var configuracion = new ConfiguracionEstrategiaPuntuacion();
        Assert.AreEqual(default, configuracion.FechaYHoraUltimoCambio);
    }
}
