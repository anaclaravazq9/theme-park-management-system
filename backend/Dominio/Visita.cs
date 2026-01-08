using System.Text.Json.Serialization;
using Excepciones;

namespace Dominio;

public class Visita
{
    public int Id { get; set; }
    public DateTime FechaYHoraIngreso { get; set; }
    public DateTime? FechaYHoraEgreso { get; set; }
    public Usuario Visitante { get; set; }
    public Atraccion AtraccionVisitada { get; set; }
    [JsonIgnore]
    public Ticket Ticket { get; set; }
    public bool FueDuranteEventoEspecial { get; set; }

    public Visita()
    {
        Visitante = null!;
        AtraccionVisitada = null!;
        Ticket = null!;

        // Constructor vacío para EF
    }

    public Visita(DateTime fechaYHoraIngreso, Usuario visitante, Atraccion atraccionVisitada, Ticket ticket, bool fueDuranteEventoEspecial)
    {
        ValidarVisitante(visitante);
        ValidarAtraccion(atraccionVisitada);
        ValidarFechaNoDefault(fechaYHoraIngreso);
        ValidarCapacidadDeAtraccion(atraccionVisitada);
        ValidarEdadMinima(visitante, atraccionVisitada, fechaYHoraIngreso);
        ValidarTicketNoNull(ticket);
        ValidarTicketEsValido(ticket, atraccionVisitada, fechaYHoraIngreso);
        FechaYHoraIngreso = fechaYHoraIngreso;
        FechaYHoraEgreso = null;
        Visitante = visitante;
        AtraccionVisitada = atraccionVisitada;
        Ticket = ticket;
        FueDuranteEventoEspecial = fueDuranteEventoEspecial;
    }

    public void RegistrarEgreso(DateTime fechaEgreso)
    {
        ValidarFechaNoDefault(fechaEgreso);
        ValidarFechaIngresoAnteriorAEgreso(FechaYHoraIngreso, fechaEgreso);
        FechaYHoraEgreso = fechaEgreso;
    }

    public bool HaFinalizado()
    {
        return FechaYHoraEgreso.HasValue;
    }

    public bool ComenzoEnRango(DateTime inicio, DateTime fin)
    {
        return FechaYHoraIngreso >= inicio && FechaYHoraIngreso <= fin;
    }

    public bool CorrespondeAAtraccion(int idAtraccion)
    {
        return AtraccionVisitada.Id == idAtraccion;
    }

    private void ValidarVisitante(Usuario visitante)
    {
        if(visitante == null)
        {
            throw new ExcepcionDeArgumento("El visitante no puede ser nulo.");
        }
    }

    private void ValidarAtraccion(Atraccion atraccion)
    {
        if(atraccion == null)
        {
            throw new ExcepcionDeArgumento("La atracción no puede ser nula.");
        }
    }

    private void ValidarTicketNoNull(Ticket ticket)
    {
        if(ticket == null)
        {
            throw new ExcepcionDeArgumento("El ticket no puede ser nulo.");
        }
    }

    private void ValidarFechaNoDefault(DateTime fecha)
    {
        if(fecha == default)
        {
            throw new ExcepcionDeArgumento("La fecha no puede ser el valor por defecto.");
        }
    }

    private void ValidarCapacidadDeAtraccion(Atraccion atraccion)
    {
        if(!atraccion.TieneCupo())
        {
            throw new ExcepcionDeNegocio("La atracción no tiene cupos disponibles.");
        }
    }

    private void ValidarEdadMinima(Usuario visitante, Atraccion atraccion, DateTime fechaActual)
    {
        if(!visitante.SuperaEdadMinima(atraccion.EdadMinima, fechaActual))
        {
            throw new ExcepcionDeArgumento("El visitante no cumple con la edad mínima requerida para la atracción.");
        }
    }

    private void ValidarTicketEsValido(Ticket ticket, Atraccion atraccion, DateTime fechaIngreso)
    {
        if(!ticket.EsValido(atraccion.Id, fechaIngreso))
        {
            throw new ExcepcionDeNegocio("El ticket no es válido para la atracción en la fecha de ingreso.");
        }
    }

    private void ValidarFechaIngresoAnteriorAEgreso(DateTime fechaIngreso, DateTime fechaEgreso)
    {
        if(fechaEgreso <= fechaIngreso)
        {
            throw new ExcepcionDeArgumento("La fecha de egreso debe ser posterior a la fecha de ingreso.");
        }
    }
}
