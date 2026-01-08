using System.Text.Json;
using Dominio;
using Dominio.Enums;
using Dominio.Puntuaciones;

namespace Tests.DominioTests.PuntuacionesTests;

[TestClass]
public class PuntuacionPorAtraccionTests
{
    private EstrategiaPuntuacion? _puntuacion;
    private readonly Usuario _visitante = Usuario.CrearVisitante("Juan", "Pérez", "juan@perez.com", "contraseña123", new DateTime(1999, 1, 1));
    private static readonly DateTime _fechaDeTicket = DateTime.Now;
    private readonly Ticket _ticket = new TicketGeneral(_fechaDeTicket);

    [TestInitialize]
    public void Setup()
    {
        _puntuacion = new PuntuacionPorAtraccion();
        _visitante.AgregarTicket(_ticket);
    }

    [TestMethod]
    public void Constructor_InicializaPuntuacionPorAtraccion_Correctamente()
    {
        Assert.IsNotNull(_puntuacion);
    }

    [TestMethod]
    public void Constructor_InicializaPuntuacionPorAtraccion_ConTipoCorrecto()
    {
        Assert.AreEqual("Atracción", _puntuacion.Tipo);
    }

    [TestMethod]
    public void CalcularPuntos_ConUnaVisitaSimulador_RetornaPuntosCorrectos()
    {
        var montanaRusa = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty);
        var espectaculo = new Atraccion("Espectáculo", TipoDeAtraccion.Espectaculo, 20, 200,
            string.Empty);
        var zonaInteractiva = new Atraccion("Zona interactiva", TipoDeAtraccion.ZonaInteractiva, 15, 150,
            string.Empty);
        var simulador = new Atraccion("Simulador", TipoDeAtraccion.Simulador, 5, 50,
            string.Empty);

        var visita1 = new Visita(_fechaDeTicket, _visitante, montanaRusa, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita2 = new Visita(_fechaDeTicket, _visitante, zonaInteractiva, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita3 = new Visita(_fechaDeTicket, _visitante, espectaculo, _ticket, false);
        visita3.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita4 = new Visita(_fechaDeTicket, _visitante, simulador, _ticket, false);
        visita4.RegistrarEgreso(_fechaDeTicket.AddHours(2));

        var puntos = CalcularPuntos(visita4, [visita1, visita2, visita3]);
        Assert.AreEqual(8, puntos);
    }

    [TestMethod]
    public void CalcularPuntos_ConUnaVisitaMontanaRusa_RetornaPuntosCorrectos()
    {
        var montanaRusa = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty);
        var espectaculo = new Atraccion("Espectáculo", TipoDeAtraccion.Espectaculo, 20, 200,
            string.Empty);
        var zonaInteractiva = new Atraccion("Zona interactiva", TipoDeAtraccion.ZonaInteractiva, 15, 150,
            string.Empty);
        var simulador = new Atraccion("Simulador", TipoDeAtraccion.Simulador, 5, 50,
            string.Empty);

        var visita1 = new Visita(_fechaDeTicket, _visitante, simulador, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita2 = new Visita(_fechaDeTicket, _visitante, zonaInteractiva, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita3 = new Visita(_fechaDeTicket, _visitante, espectaculo, _ticket, false);
        visita3.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita4 = new Visita(_fechaDeTicket, _visitante, montanaRusa, _ticket, false);
        visita4.RegistrarEgreso(_fechaDeTicket.AddHours(2));

        var puntos = CalcularPuntos(visita4, [visita1, visita2, visita3]);
        Assert.AreEqual(10, puntos);
    }

    [TestMethod]
    public void CalcularPuntos_ConUnaVisitaEspectaculo_RetornaPuntosCorrectos()
    {
        var montanaRusa = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty);
        var espectaculo = new Atraccion("Espectáculo", TipoDeAtraccion.Espectaculo, 20, 200,
            string.Empty);
        var zonaInteractiva = new Atraccion("Zona interactiva", TipoDeAtraccion.ZonaInteractiva, 15, 150,
            string.Empty);
        var simulador = new Atraccion("Simulador", TipoDeAtraccion.Simulador, 5, 50,
            string.Empty);

        var visita1 = new Visita(_fechaDeTicket, _visitante, montanaRusa, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita2 = new Visita(_fechaDeTicket, _visitante, zonaInteractiva, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita3 = new Visita(_fechaDeTicket, _visitante, simulador, _ticket, false);
        visita3.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita4 = new Visita(_fechaDeTicket, _visitante, espectaculo, _ticket, false);
        visita4.RegistrarEgreso(_fechaDeTicket.AddHours(2));

        var puntos = CalcularPuntos(visita4, [visita1, visita2, visita3]);
        Assert.AreEqual(6, puntos);
    }

    [TestMethod]
    public void CalcularPuntos_ConUnaVisitaZonaInteractiva_RetornaPuntosCorrectos()
    {
        var montanaRusa = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty);
        var espectaculo = new Atraccion("Espectáculo", TipoDeAtraccion.Espectaculo, 20, 200,
            string.Empty);
        var zonaInteractiva = new Atraccion("Zona interactiva", TipoDeAtraccion.ZonaInteractiva, 15, 150,
            string.Empty);
        var simulador = new Atraccion("Simulador", TipoDeAtraccion.Simulador, 5, 50,
            string.Empty);

        var visita1 = new Visita(_fechaDeTicket, _visitante, montanaRusa, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita2 = new Visita(_fechaDeTicket, _visitante, simulador, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita3 = new Visita(_fechaDeTicket, _visitante, espectaculo, _ticket, false);
        visita3.RegistrarEgreso(_fechaDeTicket.AddHours(1));
        var visita4 = new Visita(_fechaDeTicket, _visitante, zonaInteractiva, _ticket, false);
        visita4.RegistrarEgreso(_fechaDeTicket.AddHours(2));

        var puntos = CalcularPuntos(visita4, [visita1, visita2, visita3]);
        Assert.AreEqual(4, puntos);
    }

    private int CalcularPuntos(Visita visita, List<Visita> visitas)
    {
        var jsonVisita = JsonSerializer.Serialize(visita);
        var jsonVisitas = JsonSerializer.Serialize(visitas);
        return _puntuacion.CalcularPuntos(jsonVisita, jsonVisitas);
    }
}
