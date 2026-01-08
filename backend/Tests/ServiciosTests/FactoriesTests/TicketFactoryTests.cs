using Dominio;
using Excepciones;
using Servicios.Factories;

namespace Tests.ServiciosTests.FactoriesTests;

[TestClass]
public class TicketFactoryTests
{
    private EventoEspecial _eventoEspecial = null!;
    private DateTime _fecha;

    [TestInitialize]
    public void Setup()
    {
        _eventoEspecial = new EventoEspecial("halloween", DateTime.Today.AddYears(1), 10, 50);
        _fecha = DateTime.Today.AddYears(1);
    }

    [TestMethod]
    public void CrearTicket_ConTipoGeneral_FuncionaCorrectamente()
    {
        var tipo = "General";
        var ticket = TicketFactory.CrearTicket(_fecha, tipo, null);
        Assert.IsNotNull(ticket);
        Assert.AreEqual(typeof(TicketGeneral), ticket.GetType());
    }

    [TestMethod]
    public void CrearTicket_ConTipoEspecial_FuncionaCorrectamente()
    {
        var tipo = "Especial";
        var ticket = TicketFactory.CrearTicket(_fecha, tipo, _eventoEspecial);
        Assert.IsNotNull(ticket);
        Assert.AreEqual(typeof(TicketEspecial), ticket.GetType());
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearTicket_ConOtroTipoNoValido_LanzaExcepcion()
    {
        var tipo = "NoValido";
        TicketFactory.CrearTicket(_fecha, tipo, null);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearTicket_ConTipoEspecialYEventoNulo_LanzaExcepcion()
    {
        var tipo = "Especial";
        TicketFactory.CrearTicket(_fecha, tipo, null);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearTicket_ConTipoGeneralYEventoNONulo_LanzaExcepcion()
    {
        var tipo = "General";
        TicketFactory.CrearTicket(_fecha, tipo, _eventoEspecial);
    }
}
