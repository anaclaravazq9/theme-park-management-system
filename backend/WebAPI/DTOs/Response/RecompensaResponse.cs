using Dominio;

namespace WebAPI.DTOs.Response;

public class RecompensaResponse(Recompensa recompensa)
{
    public int Id { get; } = recompensa.Id;
    public string Nombre { get; } = recompensa.Nombre;
    public string Descripcion { get; } = recompensa.Descripcion;
    public int CostoPuntos { get; } = recompensa.CostoPuntos;
    public int CantidadDisponible { get; } = recompensa.CantidadDisponible;
    public string? NivelMembresiaRequerido { get; } = recompensa.NivelMembresiaRequerido.ToString();
}
