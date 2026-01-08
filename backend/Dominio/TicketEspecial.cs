using Excepciones;

namespace Dominio;

public class TicketEspecial : Ticket
{
    public EventoEspecial EventoEspecial { get; private set; }

    public TicketEspecial()
    {
        EventoEspecial = null!;

        // Constructor para EF
    }

    public TicketEspecial(DateTime fecha, EventoEspecial eventoEspecial)
    {
        ValidarFechaNoDefault(fecha);
        ValidarEventoEspecialNoNull(eventoEspecial);
        ValidarFechaTicketEstaDentroDelRangoDelEvento(eventoEspecial, fecha);
        QR = Guid.NewGuid();
        Fecha = fecha;
        EventoEspecial = eventoEspecial;
    }

    public int ObtenerIdEvento()
    {
        return EventoEspecial.Id;
    }

    public override bool EsValido(int idAtraccion, DateTime fecha)
    {
        return EventoEspecial.EstaEnCursoEn(fecha) && EventoEspecial.AtraccionesIncluidas.Any(a => a.Id == idAtraccion);
    }

    private void ValidarEventoEspecialNoNull(EventoEspecial eventoEspecial)
    {
        if(eventoEspecial == null)
        {
            throw new ExcepcionDeArgumento("El evento especial no puede ser nulo.");
        }
    }

    private void ValidarFechaTicketEstaDentroDelRangoDelEvento(EventoEspecial eventoEspecial, DateTime fecha)
    {
        if(fecha < eventoEspecial.FechaYHoraInicio.Date || fecha > eventoEspecial.FechaYHoraFin.Date)
        {
            throw new ExcepcionDeArgumento("La fecha del ticket debe estar dentro del rango del evento especial.");
        }
    }
}
