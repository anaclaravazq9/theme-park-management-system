using Dominio;
using Dominio.Enums;

namespace WebAPI.DTOs.Request;

public class ModificarAtraccionRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string TipoDeAtraccion { get; set; } = string.Empty;
    public int EdadMinima { get; set; }
    public int CapacidadMaxima { get; set; }
    public string Descripcion { get; set; } = string.Empty;

    public Dominio.Atraccion AEntidad()
    {
        return new Atraccion(Nombre, Enum.Parse<TipoDeAtraccion>(TipoDeAtraccion, true), EdadMinima, CapacidadMaxima, Descripcion);
    }
}
