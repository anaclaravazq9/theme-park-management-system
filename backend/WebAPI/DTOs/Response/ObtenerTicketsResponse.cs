using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerTicketsResponse(List<Ticket> tickets)
{
    public List<ObtenerTicketResponse> Tickets { get; } = tickets.Select(t => new ObtenerTicketResponse(t)).ToList();
}
