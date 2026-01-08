using Dominio;
using IServicios.IGestores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorTicketsTests
{
    private ControladorTickets? _controladorTickets;
    private readonly DateTime _fechaValida = DateTime.Today.AddDays(1);
    private readonly Usuario _visitanteValido = Usuario.CrearVisitante("Ana", "Pérez", "ana@correo.com", "1234", new DateTime(2000, 5, 5));
    private Ticket? _ticketGeneral;
    private Ticket? _ticketEspecial;
    private EventoEspecial? _eventoEspecial;

    [TestInitialize]
    public void Setup()
    {
        _visitanteValido.Id = 1;
        _eventoEspecial = new EventoEspecial("Show Nocturno", _fechaValida, 20, 100);
        _ticketGeneral = new TicketGeneral(_fechaValida) { Id = 10 };
        _ticketEspecial = new TicketEspecial(_fechaValida, _eventoEspecial!) { Id = 20 };
    }

    [TestMethod]
    public void Constructor_InicializaControlador()
    {
        var gestorTickets = new Mock<IGestorTickets>(MockBehavior.Strict);
        _controladorTickets = new ControladorTickets(gestorTickets.Object);
        Assert.IsNotNull(_controladorTickets);
    }

    [TestMethod]
    public void AgregarTicket_DevuelveTicketCreado()
    {
        var gestorTickets = new Mock<IGestorTickets>(MockBehavior.Strict);
        gestorTickets.Setup(g => g.AgregarTicket(
                _visitanteValido.Id,
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<int?>()))
            .Returns(_ticketGeneral!);

        _controladorTickets = CrearControladorConGestor(gestorTickets, _visitanteValido);
        var request = CrearRequest("General", _fechaValida);

        var resultado = _controladorTickets.AgregarTicket(request).Result as CreatedResult;
        var respuesta = resultado.Value as CrearTicketResponse;

        gestorTickets.VerifyAll();
        Assert.AreEqual(_ticketGeneral!.Id, respuesta!.Id);
        Assert.AreEqual(_ticketGeneral.Fecha, respuesta.Fecha);
        Assert.AreEqual(_ticketGeneral.QR, respuesta.QR);
    }

    [TestMethod]
    public void AgregarTicketEspecial_DevuelveTicketConEvento()
    {
        var gestorTickets = new Mock<IGestorTickets>(MockBehavior.Strict);
        gestorTickets.Setup(g => g.AgregarTicket(
                _visitanteValido.Id,
                It.IsAny<string>(),
                It.IsAny<DateTime>(),
                It.IsAny<int?>()))
            .Returns(_ticketEspecial!);

        _controladorTickets = CrearControladorConGestor(gestorTickets, _visitanteValido);
        var request = CrearRequest("Especial", _fechaValida, _eventoEspecial!.Id);

        var resultado = _controladorTickets.AgregarTicket(request).Result as CreatedResult;
        var respuesta = resultado!.Value as CrearTicketResponse;

        gestorTickets.VerifyAll();
        Assert.AreEqual(_ticketEspecial.Id, respuesta!.Id);
        Assert.AreEqual(_eventoEspecial.Id, respuesta.EventoId);
    }

    [TestMethod]
    public void ObtenerTickets_DevuelveOkConTickets()
    {
        var gestorTickets = new Mock<IGestorTickets>(MockBehavior.Strict);
        var listaTickets = new List<Ticket>
        {
            new TicketGeneral(_fechaValida) { Id = 1 },
            new TicketGeneral(_fechaValida.AddDays(1)) { Id = 2 }
        };

        gestorTickets.Setup(g => g.ObtenerTickets(_visitanteValido.Id, true))
            .Returns(listaTickets);

        _controladorTickets = CrearControladorConGestor(gestorTickets, _visitanteValido);

        var resultado = _controladorTickets.ObtenerTickets(true).Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerTicketsResponse;

        gestorTickets.VerifyAll();
        Assert.AreEqual(2, respuesta!.Tickets.Count);
        Assert.AreEqual(listaTickets[0].Id, respuesta.Tickets[0].Id);
        Assert.IsNull(respuesta.Tickets[0].EventoId);
    }

    [TestMethod]
    public void ObtenerTickets_SinTickets_DevuelveListaVacia()
    {
        var gestorTickets = new Mock<IGestorTickets>(MockBehavior.Strict);
        gestorTickets.Setup(g => g.ObtenerTickets(_visitanteValido.Id, false))
            .Returns([]);

        _controladorTickets = CrearControladorConGestor(gestorTickets, _visitanteValido);

        var resultado = _controladorTickets.ObtenerTickets(false).Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerTicketsResponse;

        gestorTickets.VerifyAll();
        Assert.AreEqual(0, respuesta!.Tickets.Count);
    }

    [TestMethod]
    public void ObtenerTickets_DevuelveOkConTicketEspecial()
    {
        var gestorTickets = new Mock<IGestorTickets>(MockBehavior.Strict);
        var listaTickets = new List<Ticket>
        {
            new TicketEspecial(_fechaValida, _eventoEspecial!) { Id = 5 }
        };

        gestorTickets.Setup(g => g.ObtenerTickets(_visitanteValido.Id, true))
            .Returns(listaTickets);

        _controladorTickets = CrearControladorConGestor(gestorTickets, _visitanteValido);

        var resultado = _controladorTickets.ObtenerTickets(true).Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerTicketsResponse;

        gestorTickets.VerifyAll();
        Assert.AreEqual(1, respuesta!.Tickets.Count);
        Assert.AreEqual(listaTickets[0].Id, respuesta.Tickets[0].Id);
        Assert.AreEqual(listaTickets[0].Fecha, respuesta.Tickets[0].Fecha);
        Assert.AreEqual(listaTickets[0].QR, respuesta.Tickets[0].QR);
        Assert.AreEqual(_eventoEspecial!.Id, respuesta.Tickets[0].EventoId);
    }

    private ControladorTickets CrearControladorConGestor(Mock<IGestorTickets> gestor, Usuario? usuario = null)
    {
        var controlador = new ControladorTickets(gestor.Object);
        controlador.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        if(usuario != null)
        {
            controlador.ControllerContext.HttpContext.Items["usuario"] = usuario;
        }

        return controlador;
    }

    private CrearTicketRequest CrearRequest(string tipo, DateTime fecha, int? eventoId = null)
    {
        return new CrearTicketRequest
        {
            TipoTicket = tipo,
            Fecha = fecha,
            EventoId = eventoId
        };
    }
}
