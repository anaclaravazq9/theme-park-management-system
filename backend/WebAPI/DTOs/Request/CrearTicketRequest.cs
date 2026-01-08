namespace WebAPI.DTOs.Request;

public class CrearTicketRequest
{
    public string TipoTicket { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public int? EventoId { get; set; }
}
