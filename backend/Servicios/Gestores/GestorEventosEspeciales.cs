using Dominio;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;

namespace Servicios.Gestores;

public class GestorEventosEspeciales(IRepositorio<EventoEspecial> repositorioEventosEspeciales, IRepositorio<Atraccion> repositorioAtracciones, IServicioFechaHora servicioFechaHora) : IGestorEventosEspeciales
{
    private readonly IRepositorio<EventoEspecial> _repositorioEventosEspeciales = repositorioEventosEspeciales;
    private readonly IRepositorio<Atraccion> _repositorioAtracciones = repositorioAtracciones;
    private readonly IServicioFechaHora _servicioFechaHora = servicioFechaHora;
    public EventoEspecial CrearEventoEspecial(EventoEspecial eventoAAgregar, List<int> atraccionesIncluidas)
    {
        ValidarEventoNoNulo(eventoAAgregar);
        ValidarAtraccionesIncluidasNoNulo(atraccionesIncluidas);
        ValidarNombreUnico(eventoAAgregar.Nombre);

        ValidarFechaEventoPosteriorAFechaActual(eventoAAgregar.FechaYHoraInicio);

        var idsAtraccionesDistintas = atraccionesIncluidas.Distinct().ToList();
        var atracciones = _repositorioAtracciones.ObtenerTodos(a => idsAtraccionesDistintas.Contains(a.Id));
        ValidarAtraccionesExistentes(atracciones, idsAtraccionesDistintas);
        ValidarAtraccionesSinIncidenciasTemporales(atracciones, eventoAAgregar.FechaYHoraInicio, eventoAAgregar.FechaYHoraFin);
        eventoAAgregar.AgregarAtraccionesIncluidas(atracciones);
        _repositorioEventosEspeciales.Agregar(eventoAAgregar);
        return eventoAAgregar;
    }

    public void EliminarEventoEspecial(int idEvento)
    {
        var eventoAEliminar = _repositorioEventosEspeciales.Obtener(e => e.Id == idEvento);
        ValidarEventoNoNulo(eventoAEliminar);
        ValidarEventoNoComenzadoNiFinalizado(eventoAEliminar);
        _repositorioEventosEspeciales.Eliminar(eventoAEliminar);
    }

    public List<EventoEspecial> ObtenerEventos(bool noFinalizados)
    {
        var todos = _repositorioEventosEspeciales.ObtenerTodos();

        if(!noFinalizados)
        {
            return todos;
        }

        var fechaActual = _servicioFechaHora.ObtenerFechaActual();
        return todos.Where(e => e.FechaYHoraFin >= fechaActual).ToList();
    }

    private void ValidarEventoNoNulo(EventoEspecial evento)
    {
        if(evento == null)
        {
            throw new ExcepcionNoEncontrado("El evento no existe.");
        }
    }

    private void ValidarAtraccionesIncluidasNoNulo(List<int> atraccionesIncluidas)
    {
        if(atraccionesIncluidas == null)
        {
            throw new ExcepcionDeArgumento("La lista de atracciones incluidas no puede ser nula.");
        }
    }

    private void ValidarAtraccionesSinIncidenciasTemporales(List<Atraccion> atracciones, DateTime fechaInicioEvento, DateTime fechaFinEvento)
    {
        var atraccionesConIncidenciasTemporales = atracciones
            .Where(a => a.IncidenciasActivas.Any(i =>
                i.EsTemporal() &&
                i.TemporalEstaActivaEnRango(fechaInicioEvento, fechaFinEvento)))
            .ToList();

        if(atraccionesConIncidenciasTemporales.Any())
        {
            throw new ExcepcionDeNegocio("Una o más atracciones tienen incidencias temporales activas para esas fechas.");
        }
    }

    private void ValidarNombreUnico(string eventoNombre)
    {
        if(_repositorioEventosEspeciales.Existe(e => e.Nombre == eventoNombre))
        {
            throw new ExcepcionDeNegocio("El nombre del evento especial ya existe.");
        }
    }

    private void ValidarFechaEventoPosteriorAFechaActual(DateTime eventoFechaYHoraInicio)
    {
        if(eventoFechaYHoraInicio <= _servicioFechaHora.ObtenerFechaActual())
        {
            throw new ExcepcionDeNegocio("La fecha del evento debe ser posterior a la fecha actual.");
        }
    }

    private void ValidarAtraccionesExistentes(List<Atraccion> atracciones, List<int> ids)
    {
        if(atracciones.Count != ids.Count)
        {
            throw new ExcepcionNoEncontrado("Una o más atracciones no existen.");
        }
    }

    private void ValidarEventoNoComenzadoNiFinalizado(EventoEspecial evento)
    {
        var ahora = _servicioFechaHora.ObtenerFechaActual();
        if(evento.FechaYHoraInicio <= ahora)
        {
            throw new ExcepcionDeNegocio("No se puede eliminar un evento que ya comenzó o finalizó.");
        }
    }
}
