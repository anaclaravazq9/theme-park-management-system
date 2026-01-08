using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerTicketResponse
{
    public int Id { get; set; }
    public Guid QR { get; set; }
    public DateTime Fecha { get; set; }
    public int? EventoId { get; set; }

    public ObtenerTicketResponse(Ticket ticket)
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
