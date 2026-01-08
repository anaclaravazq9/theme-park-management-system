using Dominio.Configuraciones;
using Excepciones;

namespace Tests.DominioTests.ConfiguracionesTests;

[TestClass]
public class ConfiguracionFechaHoraTests
{
    private ConfiguracionFechaHora? _configuracion;

    [TestInitialize]
    public void Setup()
    {
        _configuracion = new ConfiguracionFechaHora();
    }

    [TestMethod]
    public void Constructor_CreaConfiguracionFechaHora_()
    {
        Assert.IsNotNull(_configuracion);
    }

    [TestMethod]
    public void SePuedeAsignarId()
    {
        _configuracion.Id = 2;
        Assert.AreEqual(2, _configuracion.Id);
    }

    [TestMethod]
    public void FechaYHoraActual_DevueleveFechaActual()
    {
        DateTime actual = _configuracion.FechaYHoraActual();
        DateTime ahora = DateTime.Now;
        Assert.IsTrue((actual - ahora).TotalSeconds < 1); // tolerancia de 1 segundo
    }

    [TestMethod]
    public void Configurar_CambiaLaFechaYHoraActual()
    {
        DateTime nuevaFecha = DateTime.Today.AddYears(3);
        _configuracion.Configurar(nuevaFecha);
        DateTime actual = _configuracion.FechaYHoraActual();
        Assert.IsTrue((nuevaFecha - actual).TotalSeconds < 1); // tolerancia de 1 segundo
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void Configurar_LanzaExcepcionSiLaFechaEsAnteriorALaActual()
    {
        DateTime nuevaFecha = DateTime.Today.AddYears(-3);
        _configuracion.Configurar(nuevaFecha);
    }
}
