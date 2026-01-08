using Dominio;
using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/tickets")]
[ApiController]
public class ControladorTickets(IGestorTickets gestorTickets) : Controller
{
    private readonly IGestorTickets _gestorTickets = gestorTickets;

    [HttpPost]
    [FiltroAutorizacion(TipoRol.Visitante)]
    public ActionResult<CrearTicketResponse> AgregarTicket(CrearTicketRequest ticketRequest)
    {
        var usuarioActual = HttpContext.Items["usuario"] as Usuario;
        var ticket = _gestorTickets.AgregarTicket(usuarioActual!.Id, ticketRequest.TipoTicket, ticketRequest.Fecha, ticketRequest.EventoId);
        return Created(string.Empty, new CrearTicketResponse(ticket));
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Visitante)]
    public ActionResult<ObtenerTicketsResponse> ObtenerTickets([FromQuery] bool vigente = false)
    {
        var usuarioActual = HttpContext.Items["usuario"] as Usuario;
        var tickets = _gestorTickets.ObtenerTickets(usuarioActual!.Id, vigente);
        return Ok(new ObtenerTicketsResponse(tickets));
    }
}
