using Dominio;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class VisitaTests
{
    private Usuario _visitante = null;
    private Atraccion _atraccionVisitada = null;
    private readonly bool _fueDuranteEventoEspecial = false;
    private readonly DateTime _fechaYHoraIngreso = new DateTime(2023, 10, 5, 14, 30, 0);
    private readonly DateTime _fechaNacimientoValida = new DateTime(1999, 4, 5);
    private Visita _visita = null;
    private Ticket _ticket = null;

    [TestInitialize]
    public void TestInitialize()
    {
        _atraccionVisitada = new Atraccion("Montaña Rusa", Dominio.Enums.TipoDeAtraccion.MontanaRusa, 10, 20, "Emocionante atracción con giros y caídas.");
        _atraccionVisitada.Id = 1;
        _visitante = Usuario.CrearVisitante("Juan", "Perez", "ana@martinez.com", "contra123$", _fechaNacimientoValida);
        _ticket = new TicketGeneral(new DateTime(2023, 10, 5));
        _visita = new Visita(_fechaYHoraIngreso, _visitante, _atraccionVisitada, _ticket, _fueDuranteEventoEspecial);
    }

    [TestMethod]
    public void Constructor_InicializaCorrectamenteFechaYHoraIngreso()
    {
        Assert.AreEqual(_visita.FechaYHoraIngreso, _fechaYHoraIngreso);
    }

    [TestMethod]
    public void Constructor_InicializaCorrectamenteVisitante()
    {
        Assert.AreEqual(_visita.Visitante, _visitante);
    }

    [TestMethod]
    public void Constructor_InicializaCorrectamenteAtraccionVisitada()
    {
        Assert.AreEqual(_visita.AtraccionVisitada, _atraccionVisitada);
    }

    [TestMethod]
    public void Constructor_InicializaCorrectamenteTicket()
    {
        Assert.AreEqual(_visita.Ticket, _ticket);
    }

    [TestMethod]
    public void Constructor_InicializaCorrectamenteFueDuranteEventoEspecial()
    {
        Assert.AreEqual(_visita.FueDuranteEventoEspecial, _fueDuranteEventoEspecial);
    }

    [TestMethod]
    public void Constructor_AsignaIngresoYDejaEgresoEnNull()
    {
        var visita = new Visita(_fechaYHoraIngreso, _visitante, _atraccionVisitada, _ticket, false);

        Assert.AreEqual(_fechaYHoraIngreso, visita.FechaYHoraIngreso);
        Assert.IsNull(visita.FechaYHoraEgreso);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_VisitanteNoPuedeSerNulo()
    {
        new Visita(_fechaYHoraIngreso, null, _atraccionVisitada, _ticket, false);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_AtraccionNoPuedeSerNula()
    {
        new Visita(_fechaYHoraIngreso, _visitante, null, _ticket, false);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_TicketNoPuedeSerNulo()
    {
        new Visita(_fechaYHoraIngreso, _visitante, _atraccionVisitada, null, false);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFechaIngresoNoSeaPorDefecto()
    {
        new Visita(default, _visitante, _atraccionVisitada, _ticket, false);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void Constructor_ValidaAforoDisponibleEnAtraccion()
    {
        var atraccionSinAforo = new Atraccion("Montaña Rusa", Dominio.Enums.TipoDeAtraccion.MontanaRusa, 10, 20, "Emocionante atracción con giros y caídas.");
        atraccionSinAforo.CapacidadLibre = 0;
        new Visita(_fechaYHoraIngreso, _visitante, atraccionSinAforo, _ticket, false);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaVisitanteTengaEdadMinima()
    {
        var atraccion = new Atraccion("Montaña Rusa", Dominio.Enums.TipoDeAtraccion.MontanaRusa, 18, 20, "Emocionante atracción con giros y caídas.");
        atraccion.Id = 1;
        var visitanteMenor = Usuario.CrearVisitante("Ana", "Gomez", "ana@gmail.com", "Contra123$", DateTime.Now);
        new Visita(_fechaYHoraIngreso, visitanteMenor, atraccion, _ticket, false);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void ConstructorVisita_LanzaExcepcionSiTicketNoEsValido()
    {
        var ticketInvalido = new TicketGeneral(_fechaYHoraIngreso.AddDays(1));
        new Visita(_fechaYHoraIngreso, _visitante, _atraccionVisitada, ticketInvalido, false);
    }

    [TestMethod]
    public void Id_SePuedeAsignarYObtenerCorrectamente()
    {
        var visita = new Visita(_fechaYHoraIngreso, _visitante, _atraccionVisitada, _ticket, false);
        visita.Id = 42;
        Assert.AreEqual(42, visita.Id);
    }

    [TestMethod]
    public void RegistrarEgreso_AsignaFechaCorrectamente()
    {
        var fechaEgreso = _fechaYHoraIngreso.AddHours(2);

        _visita.RegistrarEgreso(fechaEgreso);

        Assert.AreEqual(fechaEgreso, _visita.FechaYHoraEgreso);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFechaEgresoNoSeaAnteriorAFechaIngreso()
    {
        _visita.RegistrarEgreso(_fechaYHoraIngreso.AddMinutes(-10));
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFechaEgresoNoSeaIgualAFechaIngreso()
    {
        _visita.RegistrarEgreso(_fechaYHoraIngreso);
    }

    [TestMethod]
    public void HaFinalizado_DevuelveTrueSoloSiEgresoNoEsNull()
    {
        Assert.IsFalse(_visita.HaFinalizado());

        _visita.RegistrarEgreso(_fechaYHoraIngreso.AddHours(1));
        Assert.IsTrue(_visita.HaFinalizado());
    }

    [TestMethod]
    public void ComenzoEnRango_DevuelveTrueSiEgresoDentroDelRango()
    {
        Assert.IsTrue(_visita.ComenzoEnRango(_fechaYHoraIngreso, _fechaYHoraIngreso.AddHours(1)));
    }

    [TestMethod]
    public void ComenzoEnRango_DevuelveFalseSiIngresoFueraDelRangoSuperior()
    {
        _visita.FechaYHoraIngreso = _fechaYHoraIngreso.AddDays(1);

        Assert.IsFalse(_visita.ComenzoEnRango(_fechaYHoraIngreso, _fechaYHoraIngreso.AddHours(1)));
    }

    [TestMethod]
    public void ComenzoEnRango_DevuelveFalseSiIngresoFueraDelRangoInferior()
    {
        Assert.IsFalse(_visita.ComenzoEnRango(_fechaYHoraIngreso.AddMinutes(30), _fechaYHoraIngreso.AddHours(1)));
    }

    [TestMethod]
    public void CorrespondeAAtraccion_DevuelveFalse_SiAtraccionNoCoincide()
    {
        var visita = new Visita(_fechaYHoraIngreso, _visitante, _atraccionVisitada, _ticket, false);

        Assert.IsFalse(visita.CorrespondeAAtraccion(2));
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaVisita()
    {
        var visita = new Visita();
        Assert.IsNotNull(visita);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaVisitanteNull()
    {
        var visita = new Visita();
        Assert.IsNull(visita.Visitante);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaAtraccionNull()
    {
        var visita = new Visita();
        Assert.IsNull(visita.AtraccionVisitada);
    }

    [TestMethod]
    public void Constructor_SinParametros_InicializaTicketNull()
    {
        var visita = new Visita();
        Assert.IsNull(visita.Ticket);
    }
}
