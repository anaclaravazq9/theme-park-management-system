using Dominio;
using Dominio.Enums;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class TicketEspecialTests
{
    private TicketEspecial _ticketEspecial = null;
    private readonly DateTime _fecha = new DateTime(2025, 9, 17);
    private EventoEspecial _eventoEspecial = null;

    [TestInitialize]
    public void Setup()
    {
        var atraccion = new Atraccion("gusano loco", TipoDeAtraccion.MontanaRusa, 10, 10, "descripción")
        {
            Id = 1
        };
        _eventoEspecial = new EventoEspecial("Halloween", _fecha, 100, 10);
        _eventoEspecial.AtraccionesIncluidas = [atraccion];
        _eventoEspecial.FechaYHoraInicio = _fecha;
        _ticketEspecial = new TicketEspecial(_fecha, _eventoEspecial);
    }

    [TestMethod]
    public void ConstructorConFecha_GeneraQrYGuardaFecha()
    {
        Assert.AreNotEqual(Guid.Empty, _ticketEspecial.QR);
        Assert.AreEqual(_fecha, _ticketEspecial.Fecha);
    }

    [TestMethod]
    public void AsignarId_AsignaValorCorrectamente()
    {
        _ticketEspecial.Id = 1;
        Assert.AreEqual(1, _ticketEspecial.Id);
    }

    [TestMethod]
    public void ValidarTicket_ValidaCorrectamente()
    {
        var esValido = _ticketEspecial.EsValido(1, _fecha);
        Assert.IsTrue(esValido);
    }

    [TestMethod]
    public void ValidarTicket_DevuelveFalseSiFechaEstaFueraDelRango()
    {
        var fechaInvalida = new DateTime(2025, 9, 3);

        var esValido = _ticketEspecial.EsValido(1, fechaInvalida);
        Assert.IsFalse(esValido);
    }

    [TestMethod]
    public void ValidarTicket_DevuelveFalseSiAtraccionNoIncluida()
    {
        var esValido = _ticketEspecial.EsValido(2, _fecha);
        Assert.IsFalse(esValido);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFechaNoSeaPorDefecto()
    {
        new TicketEspecial(default, _eventoEspecial);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaEventoEspecialNoNull()
    {
        new TicketEspecial(_fecha, null);
    }

    [TestMethod]
    public void Constructor_GeneraQrDistintoDeEmpty()
    {
        Assert.AreNotEqual(Guid.Empty, _ticketEspecial.QR);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaQueTicketYEventoNoSeaPosterior()
    {
        new TicketEspecial(new DateTime(2025, 9, 20), _eventoEspecial);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaQueTicketYEventoNoSeaAnterior()
    {
        new TicketEspecial(new DateTime(2025, 9, 10), _eventoEspecial);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaTicketEspecial()
    {
        var ticket = new TicketEspecial();
        Assert.IsNotNull(ticket);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaEventoNull()
    {
        var ticket = new TicketEspecial();
        Assert.IsNull(ticket.EventoEspecial);
    }

    [TestMethod]
    public void ObtenerIdEvento_RetornaIdCorrectamente()
    {
        Assert.AreEqual(_eventoEspecial.Id, _ticketEspecial.ObtenerIdEvento());
    }
}
