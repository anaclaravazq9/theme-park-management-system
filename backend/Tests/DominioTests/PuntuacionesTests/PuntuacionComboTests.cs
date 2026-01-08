using System.Text.Json;
using Dominio;
using Dominio.Enums;
using Dominio.Puntuaciones;

namespace Tests.DominioTests.PuntuacionesTests;

[TestClass]
public class PuntuacionComboTests
{
    private EstrategiaPuntuacion? _puntuacion;
    private readonly Usuario _visitante = Usuario.CrearVisitante("Juan", "Pérez", "juan@perez.com", "contraseña123", new DateTime(1999, 1, 1));
    private static readonly DateTime _fechaDeTicket = new DateTime(2026, 4, 12, 10, 0, 0);
    private readonly Ticket _ticket = new TicketGeneral(_fechaDeTicket);

    [TestInitialize]
    public void Setup()
    {
        _puntuacion = new PuntuacionCombo();
        _visitante.AgregarTicket(_ticket);
    }

    [TestMethod]
    public void Constructor_InicializaPuntuacionCombo_Correctamente()
    {
        Assert.IsNotNull(_puntuacion);
    }

    [TestMethod]
    public void Constructor_InicializaPuntuacionCombo_ConTipoCombo()
    {
        Assert.AreEqual("Combo", _puntuacion.Tipo);
    }

    [TestMethod]
    public void CalcularPuntos_DeUnUsuarioSinCombo_RetornaPuntosCorrectosSegunPuntosPorVisita()
    {
        var atraccion = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty);

        var visita1 = new Visita(_fechaDeTicket, _visitante, atraccion, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddMinutes(10));
        var visita2 = new Visita(_fechaDeTicket.AddMinutes(11), _visitante, atraccion, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddMinutes(20));

        var puntos = CalcularPuntos(visita2, [visita1]);
        Assert.AreEqual(10, puntos); // 10 puntos por visita, sin bonus combo
    }

    [TestMethod]
    public void CalcularPuntos_DeUnUsuarioConCombo_RetornaPuntosCorrectos()
    {
        var atraccion1 = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty)
        { Id = 1 };
        var atraccion2 = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 10, 100,
            string.Empty)
        { Id = 2 };

        var visita1 = new Visita(_fechaDeTicket, _visitante, atraccion1, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddMinutes(1));
        var visita2 = new Visita(_fechaDeTicket.AddMinutes(2), _visitante, atraccion2, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddMinutes(15));

        var puntos = CalcularPuntos(visita2, [visita1]);
        Assert.AreEqual(30, puntos); // 10 puntos por visita + 20 puntos de bonus combo
    }

    [TestMethod]
    public void CalcularPuntos_VariasVisitasMismaAtraccionDentroLimite_SinBonus()
    {
        var atraccion = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 1 };

        var visita1 = new Visita(_fechaDeTicket, _visitante, atraccion, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddMinutes(1));
        var visita2 = new Visita(_fechaDeTicket.AddMinutes(2), _visitante, atraccion, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddMinutes(3));

        var puntos = CalcularPuntos(visita2, [visita1]);
        Assert.AreEqual(10, puntos); // 10, sin bonus
    }

    [TestMethod]
    public void CalcularPuntos_ComboTresVisitas_Distintas_RetornaPuntosConBonus()
    {
        var atr1 = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 1 };
        var atr2 = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 2 };
        var atr3 = new Atraccion("Tobogán gigante", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 3 };

        var v1 = new Visita(_fechaDeTicket, _visitante, atr1, _ticket, false);
        v1.RegistrarEgreso(_fechaDeTicket.AddMinutes(1));
        var v2 = new Visita(_fechaDeTicket.AddMinutes(2), _visitante, atr2, _ticket, false);
        v2.RegistrarEgreso(_fechaDeTicket.AddMinutes(5));
        var v3 = new Visita(_fechaDeTicket.AddMinutes(6), _visitante, atr3, _ticket, false);
        v3.RegistrarEgreso(_fechaDeTicket.AddMinutes(10));

        var puntos = CalcularPuntos(v3, [v1, v2]);
        Assert.AreEqual(30, puntos);
    }

    [TestMethod]
    public void CalcularPuntos_VisitasDistintasFueraLimite_SinBonus()
    {
        var atr1 = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 1 };
        var atr2 = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 2 };

        var v1 = new Visita(_fechaDeTicket, _visitante, atr1, _ticket, false);
        v1.RegistrarEgreso(_fechaDeTicket.AddMinutes(1));
        var v2 = new Visita(_fechaDeTicket.AddMinutes(31), _visitante, atr2, _ticket, false);
        v2.RegistrarEgreso(_fechaDeTicket.AddMinutes(32));

        var puntos = CalcularPuntos(v2, [v1]);  // 10, sin bonus porque la segunda visita está fuera del límite de 30 min
        Assert.AreEqual(10, puntos);
    }

    [TestMethod]
    public void CalcularPuntos_TieneEnCuentaSoloVisitasPreviasDelUsuarioDelCalculo()
    {
        var atraccion1 = new Atraccion("Montaña rusa", TipoDeAtraccion.MontanaRusa, 10, 100,
                string.Empty)
        { Id = 1 };
        var atraccion2 = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 10, 100,
                string.Empty)
        { Id = 2 };

        var otroUsuario = Usuario.CrearVisitante("Ana", "Pérez", "ana@p.com", "contraseña123", new DateTime(1998, 5, 5));
        otroUsuario.Id = 10; // usuario distinto a _visitante
        var visita1 = new Visita(_fechaDeTicket, otroUsuario, atraccion1, _ticket, false);
        visita1.RegistrarEgreso(_fechaDeTicket.AddMinutes(1));

        var visita2 = new Visita(_fechaDeTicket.AddMinutes(2), _visitante, atraccion2, _ticket, false);
        visita2.RegistrarEgreso(_fechaDeTicket.AddMinutes(15));

        var puntos = CalcularPuntos(visita2, [visita1]);
        Assert.AreEqual(10, puntos); // 10 puntos, sin combo
    }

    private int CalcularPuntos(Visita visita, List<Visita> visitas)
    {
        var jsonVisita = JsonSerializer.Serialize(visita);
        var jsonVisitas = JsonSerializer.Serialize(visitas);
        return _puntuacion.CalcularPuntos(jsonVisita, jsonVisitas);
    }
}
