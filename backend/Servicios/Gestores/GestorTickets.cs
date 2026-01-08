using Dominio;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;
using Servicios.Factories;

namespace Servicios.Gestores;

public class GestorTickets(IRepositorio<Usuario> repositorioUsuarios, IRepositorio<EventoEspecial> repositorioEventos, IServicioFechaHora servicioFechaHora) : IGestorTickets
{
    private readonly IRepositorio<Usuario> _repositorioUsuarios = repositorioUsuarios;
    private readonly IRepositorio<EventoEspecial> _repositorioEventos = repositorioEventos;
    private readonly IServicioFechaHora _servicioFechaHora = servicioFechaHora;

    public Ticket AgregarTicket(int idUsuario, string tipoTicket, DateTime fecha, int? idEvento = null)
    {
        ValidarFechaNoAnteriorAlSistema(fecha);

        var usuario = ObtenerUsuario(idUsuario);

        EventoEspecial? evento = null;
        if(EsTicketEspecial(tipoTicket))
        {
            evento = ObtenerYValidarEventoEspecial(idEvento);
        }

        ValidarCuposDisponibles(evento);

        var ticket = CrearTicket(tipoTicket, fecha, evento);

        AsociarTicketAUsuario(usuario, ticket);

        ActualizarRepositorios(usuario, evento);

        return ticket;
    }

    public List<Ticket> ObtenerTickets(int idUsuario, bool vigentes)
    {
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == idUsuario);
        if(usuario == null)
        {
            throw new ExcepcionNoEncontrado("Usuario no encontrado.");
        }

        if(vigentes)
        {
            var fechaActual = _servicioFechaHora.ObtenerFechaActual().Date;
            return usuario.Tickets
                .Where(t => t.Fecha.Date >= fechaActual)
                .ToList();
        }

        return usuario.Tickets.ToList();
    }

    private void ValidarFechaNoAnteriorAlSistema(DateTime fecha)
    {
        if(fecha < _servicioFechaHora.ObtenerFechaActual().Date)
        {
            throw new ExcepcionDeArgumento(
                "La fecha del ticket no puede ser menor a la fecha actual.");
        }
    }

    private Usuario ObtenerUsuario(int idUsuario)
    {
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == idUsuario);
        if(usuario == null)
        {
            throw new ExcepcionNoEncontrado("Usuario no encontrado.");
        }

        return usuario;
    }

    private bool EsTicketEspecial(string tipoTicket)
    {
        return string.Equals(tipoTicket, "Especial", StringComparison.OrdinalIgnoreCase);
    }

    private EventoEspecial ObtenerYValidarEventoEspecial(int? idEvento)
    {
        if(!idEvento.HasValue)
        {
            throw new ExcepcionDeArgumento("El id del evento no puede ser nulo para un ticket especial.");
        }

        var evento = _repositorioEventos.Obtener(e => e.Id == idEvento.Value);
        if(evento == null)
        {
            throw new ExcepcionNoEncontrado("Evento especial no encontrado.");
        }

        if(evento.FechaYHoraInicio < _servicioFechaHora.ObtenerFechaActual())
        {
            throw new ExcepcionDeNegocio("No se pueden comprar tickets para eventos que ya comenzaron.");
        }

        return evento;
    }

    private void ValidarCuposDisponibles(EventoEspecial? evento)
    {
        if(evento != null && evento.CuposDisponibles == 0)
        {
            throw new ExcepcionDeNegocio("No hay cupos disponibles para el evento especial seleccionado.");
        }
    }

    private Ticket CrearTicket(string tipoTicket, DateTime fecha, EventoEspecial? evento)
    {
        return TicketFactory.CrearTicket(fecha, tipoTicket, evento);
    }

    private void AsociarTicketAUsuario(Usuario usuario, Ticket ticket)
    {
        usuario.AgregarTicket(ticket);
    }

    private void ActualizarRepositorios(Usuario usuario, EventoEspecial? evento)
    {
        _repositorioUsuarios.Actualizar(usuario);

        if(evento != null)
        {
            evento.OcuparCupo();
            _repositorioEventos.Actualizar(evento);
        }
    }
}
