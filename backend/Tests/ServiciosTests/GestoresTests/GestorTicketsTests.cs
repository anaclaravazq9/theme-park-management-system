using System.Linq.Expressions;
using Dominio;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;
using Moq;
using Servicios.Gestores;

namespace Tests.ServiciosTests.GestoresTests;

[TestClass]
public class GestorTicketsTests
{
    private Mock<IRepositorio<Usuario>>? _repoUsuarios;
    private Mock<IRepositorio<EventoEspecial>>? _repoEventos;
    private Mock<IServicioFechaHora>? _servicioFechaHora;
    private readonly DateTime _fechaSistema = DateTime.Now.AddYears(1);
    private EventoEspecial _eventoEspecial = null;
    private Usuario _usuario = null;

    [TestInitialize]
    public void Setup()
    {
        _repoUsuarios = new Mock<IRepositorio<Usuario>>();
        _repoEventos = new Mock<IRepositorio<EventoEspecial>>();
        _servicioFechaHora = new Mock<IServicioFechaHora>();
        _eventoEspecial = new EventoEspecial("Evento", _fechaSistema.AddDays(10), 40, 10);
        _usuario = Usuario.CrearVisitante("Ana", "Pérez", "ana@correo.com", "1234", new DateTime(2000, 5, 5));
    }

    private GestorTickets CrearGestor()
    {
        _servicioFechaHora.Setup(s => s.ObtenerFechaActual()).Returns(_fechaSistema);
        return new GestorTickets(_repoUsuarios.Object, _repoEventos.Object, _servicioFechaHora.Object);
    }

    [TestMethod]
    public void Constructor_InicializaGestor()
    {
        IGestorTickets gestor = CrearGestor();
        Assert.IsNotNull(gestor);
    }

    [TestMethod]
    public void AgregarTicket_AgregaTicketGeneral()
    {
        var fechaTicket = _fechaSistema.AddDays(10);
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);

        var gestor = CrearGestor();
        var ticket = gestor.AgregarTicket(_usuario.Id, "General", fechaTicket);

        Assert.IsNotNull(ticket);
        Assert.AreEqual(fechaTicket, ticket.Fecha);
        Assert.IsTrue(_usuario.Tickets.Contains(ticket));
        _repoUsuarios.Verify(r => r.Actualizar(_usuario), Times.Once);
    }

    [TestMethod]
    public void AgregarTicket_AgregaTicketEspecial()
    {
        var fechaTicket = _eventoEspecial.FechaYHoraInicio.Date;
        _repoUsuarios.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        _repoEventos!.Setup(r => r.Obtener(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(_eventoEspecial);

        var gestor = CrearGestor();
        var ticket = gestor.AgregarTicket(_usuario.Id, "Especial", fechaTicket, _eventoEspecial.Id);

        Assert.IsNotNull(ticket);
        Assert.AreEqual(fechaTicket, ticket.Fecha);
        Assert.AreEqual(_eventoEspecial, ((TicketEspecial)ticket).EventoEspecial);
        Assert.IsTrue(_usuario.Tickets.Contains(ticket));
        _repoUsuarios.Verify(r => r.Actualizar(_usuario), Times.Once);
        _repoEventos.Verify(r => r.Actualizar(_eventoEspecial), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void AgregarTicket_FechaMenorQueActual_LanzaExcepcion()
    {
        var fechaTicket = _fechaSistema.AddDays(-1);
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);

        var gestor = CrearGestor();
        gestor.AgregarTicket(_usuario.Id, "General", fechaTicket);
    }

    [TestMethod]
    public void ObtenerTickets_UsuarioConTicketsVigentesDevuelveSoloVigentes()
    {
        var ticketVigente = new TicketGeneral(_fechaSistema.AddDays(1));
        var ticketPasado = new TicketGeneral(_fechaSistema.AddDays(-1));
        _usuario.AgregarTicket(ticketVigente);
        _usuario.AgregarTicket(ticketPasado);
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);

        var gestor = CrearGestor();
        var tickets = gestor.ObtenerTickets(_usuario.Id, true);

        Assert.AreEqual(1, tickets.Count);
        Assert.AreEqual(ticketVigente, tickets.First());
    }

    [TestMethod]
    public void ObtenerTickets_UsuarioConTicketsDevuelveTodosCuandoNoSePideVigentes()
    {
        var usuario = Usuario.CrearVisitante(
            "Ana", "Pérez", "ana@correo.com", "1234", new DateTime(2000, 5, 5));

        var ticketVigente = new TicketGeneral(_fechaSistema.AddDays(1));
        var ticketPasado = new TicketGeneral(_fechaSistema.AddDays(-1));
        var ticketHoy = new TicketGeneral(_fechaSistema);

        usuario.AgregarTicket(ticketVigente);
        usuario.AgregarTicket(ticketPasado);
        usuario.AgregarTicket(ticketHoy);

        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(usuario);

        _servicioFechaHora!.Setup(s => s.ObtenerFechaActual())
            .Returns(_fechaSistema);

        var gestor = CrearGestor();

        var tickets = gestor.ObtenerTickets(usuario.Id, vigentes: false);

        Assert.AreEqual(3, tickets.Count);
        CollectionAssert.Contains(tickets, ticketVigente);
        CollectionAssert.Contains(tickets, ticketPasado);
        CollectionAssert.Contains(tickets, ticketHoy);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void ObtenerTickets_UsuarioNoExisteLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);

        var gestor = CrearGestor();
        gestor.ObtenerTickets(999, true);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void AgregarTicket_EventoSinCuposLanzaExcepcion()
    {
        var fechaTicket = _eventoEspecial.FechaYHoraInicio.Date;
        _eventoEspecial.CuposDisponibles = 0;

        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        _repoEventos!.Setup(r => r.Obtener(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(_eventoEspecial);

        var gestor = CrearGestor();
        gestor.AgregarTicket(_usuario.Id, "Especial", fechaTicket, _eventoEspecial.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void AgregarTicket_TicketEspecialSinIdEventoLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);

        var gestor = CrearGestor();
        gestor.AgregarTicket(_usuario.Id, "Especial", _eventoEspecial.FechaYHoraInicio.Date, null);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void AgregarTicket_TicketEspecialEventoNoExisteLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        _repoEventos!.Setup(r => r.Obtener(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns((EventoEspecial)null);

        var gestor = CrearGestor();
        gestor.AgregarTicket(_usuario.Id, "Especial", _eventoEspecial.FechaYHoraInicio.Date, 999);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void AgregarTicket_TicketEspecialEventoYaComenzoLanzaExcepcion()
    {
        var eventoPasado = new EventoEspecial("Evento Pasado", _fechaSistema.AddDays(-2), 40, 10);

        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns(_usuario);
        _repoEventos!.Setup(r => r.Obtener(It.IsAny<Expression<Func<EventoEspecial, bool>>>()))
            .Returns(eventoPasado);

        var gestor = CrearGestor();
        gestor.AgregarTicket(_usuario.Id, "Especial", _fechaSistema, eventoPasado.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void AgregarTicket_UsuarioNoExisteLanzaExcepcion()
    {
        _repoUsuarios!.Setup(r => r.Obtener(It.IsAny<Expression<Func<Usuario, bool>>>()))
            .Returns((Usuario)null);

        var gestor = CrearGestor();

        gestor.AgregarTicket(999, "General", _fechaSistema.AddDays(1));
    }
}
