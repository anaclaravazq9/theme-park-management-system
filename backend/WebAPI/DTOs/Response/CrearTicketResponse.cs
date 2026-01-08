using Dominio;

namespace WebAPI.DTOs.Response;

public class CrearTicketResponse
{
    public int Id { get; }
    public Guid QR { get; }
    public DateTime Fecha { get; }
    public int? EventoId { get; }

    public CrearTicketResponse(Ticket ticket)
    {
        Id = ticket.Id;
        QR = ticket.QR;
        Fecha = ticket.Fecha;

        if(ticket is TicketEspecial ticketEspecial)
        {
            EventoId = ticketEspecial.ObtenerIdEvento();
        }
    }
}
