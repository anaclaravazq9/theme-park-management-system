using Dominio;

namespace WebAPI.DTOs.Request;

public class CrearIncidenciaRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }

    public Incidencia AEntidad()
    {
        return new Incidencia(Nombre, Descripcion, Fecha, null);
    }
}
