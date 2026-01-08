namespace Dominio;

public class TicketGeneral : Ticket
{
    public TicketGeneral()
    {
    }

    public TicketGeneral(DateTime fecha)
    {
        ValidarFechaNoDefault(fecha);
        QR = Guid.NewGuid();
        Fecha = fecha;
    }

    public override bool EsValido(int idAtraccion, DateTime fecha)
    {
        return fecha.Date == Fecha.Date;
    }
}
