using System.Text.Json;
using Dominio;
using Dominio.Enums;
using Dominio.Puntuaciones;

namespace Tests.DominioTests.PuntuacionesTests;

[TestClass]
public class PuntuacionPorEventoTests
{
    private EstrategiaPuntuacion? _puntuacion;
    private readonly Usuario _visitante = Usuario.CrearVisitante("Juan", "Pérez", "juan@perez.com", "contraseña123", new DateTime(1999, 1, 1));
    private static readonly DateTime _fechaDeTicket = DateTime.Now;
    private readonly Ticket _ticket = new TicketGeneral(_fechaDeTicket);

    [TestInitialize]
    public void Setup()
    {
        _puntuacion = new PuntuacionPorEvento();
        _visitante.AgregarTicket(_ticket);
    }

    [TestMethod]
    public void Constructor_InicializaPuntuacionPorEvento()
    {
        Assert.IsNotNull(_puntuacion);
    }

    [TestMethod]
    public void Constructor_InicializaPuntuacionPorEvento_ConTipoCorrecto()
    {
        Assert.AreEqual("Evento", _puntuacion.Tipo);
    }

    [TestMethod]
    public void CalcularPuntos_DeVisitaSinEvento_RetornaPuntosCorrectos()
    {
        var atraccion = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty);

        var visita1 = new Visita(_fechaDeTicket, _visitante, atraccion, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita2 = new Visita(_fechaDeTicket, _visitante, atraccion, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddHours(2));

        var puntos = CalcularPuntos(visita2, [visita1]);
        Assert.AreEqual(10, puntos); // 10 sin multiplicador
    }

    [TestMethod]
    public void CalcularPuntos_DeVisitaDeEvento_RetornaPuntosCorrectos()
    {
        var atraccion = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty);

        var visita1 = new Visita(_fechaDeTicket, _visitante, atraccion, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita2 = new Visita(_fechaDeTicket, _visitante, atraccion, _ticket, true);
        visita2.RegistrarEgreso(_fechaDeTicket.AddHours(2));

        var puntos = CalcularPuntos(visita2, [visita1]);
        Assert.AreEqual(20, puntos); // 10*2 (visita se multiplica por ser en evento)
    }

    private int CalcularPuntos(Visita visita, List<Visita> visitas)
    {
        var jsonVisita = JsonSerializer.Serialize(visita);
        var jsonVisitas = JsonSerializer.Serialize(visitas);
        return _puntuacion.CalcularPuntos(jsonVisita, jsonVisitas);
    }
}
