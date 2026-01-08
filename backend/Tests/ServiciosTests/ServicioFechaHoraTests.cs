using System.Linq.Expressions;
using System.Reflection;
using Dominio.Configuraciones;
using IRepositorios;
using Moq;
using Servicios;

namespace Tests.ServiciosTests;

[TestClass]
public class ServicioFechaHoraTests
{
    private List<ConfiguracionFechaHora> _listaVacia = null!;

    [TestInitialize]
    public void Setup()
    {
        var vacia = new List<ConfiguracionFechaHora>();
        _listaVacia = vacia;
    }

    [TestMethod]
    public void Constructor_AsignaRepositorioAlCampoPrivado()
    {
        var mockRepositorio = new Mock<IRepositorio<ConfiguracionFechaHora>>();
        mockRepositorio.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<ConfiguracionFechaHora, bool>>?>()))
            .Returns(_listaVacia);
        var servicio = new ServicioFechaHora(mockRepositorio.Object);

        var field = typeof(ServicioFechaHora).GetField("_repositorio", BindingFlags.NonPublic | BindingFlags.Instance);
        var value = field.GetValue(servicio);

        Assert.AreSame(mockRepositorio.Object, value);
    }

    [TestMethod]
    public void Constructor_CreaYGuardaRegistroSiNoExiste()
    {
        var mockRepositorio = new Mock<IRepositorio<ConfiguracionFechaHora>>();
        mockRepositorio.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<ConfiguracionFechaHora, bool>>?>()))
            .Returns(_listaVacia);

        var servicioFechaHora = new ServicioFechaHora(mockRepositorio.Object);

        mockRepositorio.Verify(r => r.Agregar(It.IsAny<ConfiguracionFechaHora>()), Times.Once);

        // verifica que el método Guardar del mock mockRepositorio se haya llamado exactamente una vez con cualquier instancia
        // de ConfiguracionFechaHora durante la ejecución del test. Si no se cumple, la prueba falla.
    }

    [TestMethod]
    public void ObtenerFechaActual_DevuelveFechaDelRepositorio()
    {
        var fechaEsperada = new DateTime(2026, 4, 12, 14, 30, 0);

        var configuracion = new ConfiguracionFechaHora();
        configuracion.Configurar(fechaEsperada);

        var mockRepositorio = new Mock<IRepositorio<ConfiguracionFechaHora>>();
        _listaVacia.Add(configuracion);
        mockRepositorio.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<ConfiguracionFechaHora, bool>>?>()))
            .Returns(_listaVacia);

        var servicio = new ServicioFechaHora(mockRepositorio.Object);

        var resultado = servicio.ObtenerFechaActual();

        Assert.IsTrue(Math.Abs((fechaEsperada - resultado).TotalSeconds) <= 5); // tolerancia de 5 segundos
    }

    [TestMethod]
    public void ConfigurarFechaHora_ActualizaRepositorioConFechaValidaYDevuelveNuevaFecha()
    {
        var fechaString = "2026-04-12T14:30";
        var fechaEsperada = new DateTime(2026, 4, 12, 14, 30, 0);

        var mockRepo = new Mock<IRepositorio<ConfiguracionFechaHora>>();
        var configuracion = new ConfiguracionFechaHora();
        _listaVacia.Add(configuracion);
        mockRepo.Setup(r => r.ObtenerTodos(It.IsAny<Expression<Func<ConfiguracionFechaHora, bool>>?>()))
            .Returns(_listaVacia);

        var servicio = new ServicioFechaHora(mockRepo.Object);

        servicio.ConfigurarFechaHora(fechaString);

        mockRepo.Verify(r => r.Actualizar(It.Is<ConfiguracionFechaHora>(c =>
            Math.Abs((c.FechaYHoraActual() - fechaEsperada).TotalSeconds) <= 5)), Times.Once);
        Assert.AreEqual(fechaEsperada, servicio.ObtenerFechaActual());
    }
}
