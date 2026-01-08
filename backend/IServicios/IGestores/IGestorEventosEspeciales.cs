using Dominio;

namespace IServicios.IGestores;

public interface IGestorEventosEspeciales
{
    public EventoEspecial CrearEventoEspecial(EventoEspecial evento, List<int> atraccionesIncluidas);
    public void EliminarEventoEspecial(int idEvento);
    public List<EventoEspecial> ObtenerEventos(bool noFinalizados);
}
