using Dominio;

namespace WebAPI.DTOs.Request;

public class CrearMantenimientoPreventivoRequest
{
    public DateTime FechaInicio { get; set; }
    public int Duracion { get; set; }
    public string Descripcion { get; set; } = string.Empty;

    public MantenimientoPreventivo AEntidad()
    {
        return new MantenimientoPreventivo(FechaInicio, Duracion, Descripcion);
    }
}
