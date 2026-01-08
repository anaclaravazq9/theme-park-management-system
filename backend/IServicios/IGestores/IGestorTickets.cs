using Dominio;

namespace IServicios.IGestores;

public interface IGestorTickets
{
    public Ticket AgregarTicket(int idUsuario, string tipoTicket, DateTime fecha, int? idEvento = null);
    public List<Ticket> ObtenerTickets(int idUsuario, bool vigentes);
}
