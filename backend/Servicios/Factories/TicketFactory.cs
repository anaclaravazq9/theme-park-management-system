using Dominio;
using Excepciones;

namespace Servicios.Factories;

public static class TicketFactory
{
    public static Ticket CrearTicket(DateTime fecha, string tipo, EventoEspecial? evento)
    {
        return tipo switch
        {
            "Especial" => evento != null
                ? new TicketEspecial(fecha, evento)
                : throw new ExcepcionDeArgumento("El evento no puede ser nulo para tickets especiales."),
            "General" => evento == null
                ? new TicketGeneral(fecha)
                : throw new ExcepcionDeArgumento("El evento debe ser nulo para tickets generales."),
            _ => throw new ExcepcionDeArgumento("Tipo de ticket no válido.")
        };
    }
}
