using Dominio;
using Dominio.Enums;

namespace WebAPI.DTOs.Request;

public class CrearRecompensaRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CostoPuntos { get; set; }
    public int CantidadDisponible { get; set; }
    public string? NivelMembresiaRequerido { get; set; }

    public Recompensa AEntidad()
    {
        var membresia = string.IsNullOrEmpty(NivelMembresiaRequerido) ? (NivelMembresia?)null : Enum.Parse<NivelMembresia>(NivelMembresiaRequerido, ignoreCase: true);
        return new Recompensa(Nombre, Descripcion, CostoPuntos, CantidadDisponible, membresia);
    }
}
