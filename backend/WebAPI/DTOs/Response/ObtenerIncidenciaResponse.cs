using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerIncidenciaResponse(Incidencia incidencia)
{
    public int Id { get; } = incidencia.Id;
    public string Nombre { get; } = incidencia.Nombre;
    public string Descripcion { get; } = incidencia.Descripcion;
    public DateTime Fecha { get; } = incidencia.Fecha;
    public DateTime? FechaFin { get; } = incidencia.FechaFin;
}
