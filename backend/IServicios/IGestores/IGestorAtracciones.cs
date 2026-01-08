using Dominio;

namespace IServicios.IGestores;

public interface IGestorAtracciones
{
    public Atraccion CrearAtraccion(Atraccion atraccion);
    public void EliminarAtraccion(int idAtraccion);
    public Atraccion ModificarAtraccion(Atraccion atraccionModificada);
    public Incidencia AgregarIncidencia(Incidencia incidencia, int idAtraccion);
    public void EliminarIncidencia(int idIncidencia);

    public MantenimientoPreventivo CrearMantenimientoPreventivo(MantenimientoPreventivo mantenimiento, int idAtraccion);
    public (int Ocupados, int Libres) ConsultarAforo(int idAtraccion);

    public List<Atraccion> ObtenerAtracciones();
}
