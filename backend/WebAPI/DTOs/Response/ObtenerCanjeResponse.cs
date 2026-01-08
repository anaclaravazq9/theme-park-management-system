using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerCanjeResponse(Canje canje)
{
    public int Id { get; } = canje.Id;
    public int RecompensaId { get; } = canje.Recompensa.Id;
    public string RecompensaNombre { get; } = canje.Recompensa.Nombre;
    public string RecompensaDescripcion { get; } = canje.Recompensa.Descripcion;
    public int CostoPuntos { get; } = canje.Recompensa.CostoPuntos;
    public int CantidadDisponible { get; } = canje.Recompensa.CantidadDisponible;
    public string? NivelMembresiaRequerido { get; } = canje.Recompensa.NivelMembresiaRequerido.ToString();
    public DateTime FechaCanje { get; } = canje.FechaCanje;
    public int VisitanteId { get; } = canje.Visitante.Id;
}
