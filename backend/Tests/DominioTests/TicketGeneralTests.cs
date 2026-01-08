using Dominio;
using Dominio.Enums;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class TicketGeneralTests
{
    private TicketGeneral _ticketGeneral = null;
    private readonly DateTime _fecha = new DateTime(2025, 9, 17);
    private Atraccion _atraccion = null;

    [TestInitialize]
    public void Setup()
    {
        _ticketGeneral = new TicketGeneral(_fecha);
        _atraccion = new Atraccion("gusano loco", TipoDeAtraccion.MontanaRusa, 10, 10, "descripción");
        _atraccion.Id = 1;
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaCorrectamenteTicket()
    {
        var ticket = new TicketGeneral();
        Assert.IsNotNull(ticket);
    }

    [TestMethod]
    public void ConstructorConFecha_GeneraQrYGuardaFecha()
    {
        Assert.AreNotEqual(Guid.Empty, _ticketGeneral.QR);
        Assert.AreEqual(_fecha, _ticketGeneral.Fecha);
    }

    [TestMethod]
    public void AsignarId_AsignaValorCorrectamente()
    {
        _ticketGeneral.Id = 1;
        Assert.AreEqual(1, _ticketGeneral.Id);
    }

    [TestMethod]
    public void ValidarTicket_ValidaCorrectamente()
    {
        var esValido = _ticketGeneral.EsValido(1, _fecha);
        Assert.IsTrue(esValido);
    }

    [TestMethod]
    public void ValidarTicket_DevuelveFalseSiNoCoincide()
    {
        var fechaInvalida = new DateTime(2025, 9, 18);

        var esValido = _ticketGeneral.EsValido(1, fechaInvalida);
        Assert.IsFalse(esValido);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFechaNoSeaPorDefecto()
    {
        new TicketGeneral(default);
    }

    [TestMethod]
    public void Constructor_GeneraQrDistintoDeEmpty()
    {
        Assert.AreNotEqual(Guid.Empty, _ticketGeneral.QR);
    }
}
