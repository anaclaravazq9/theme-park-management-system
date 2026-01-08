using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerAtraccionResponse(Atraccion atraccion)
{
    public int Id { get; } = atraccion.Id;
    public string Nombre { get; } = atraccion.Nombre;
    public string TipoDeAtraccion { get; } = atraccion.TipoDeAtraccion.ToString();
    public int EdadMinima { get; } = atraccion.EdadMinima;
    public int CapacidadMaxima { get; } = atraccion.CapacidadMaxima;
    public int CapacidadLibre { get; } = atraccion.CapacidadLibre;
    public string Descripcion { get; } = atraccion.Descripcion;
    public List<ObtenerIncidenciaResponse> IncidenciasActivas { get; } = atraccion.IncidenciasActivas.Select(i => new ObtenerIncidenciaResponse(i)).ToList();
}
