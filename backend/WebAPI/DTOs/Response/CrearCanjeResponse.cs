using Dominio;

namespace WebAPI.DTOs.Response;

public class CrearCanjeResponse(Canje canje)
{
    public int Id { get; } = canje.Id;
    public Recompensa Recompensa { get; } = canje.Recompensa;
    public Usuario Visitante { get; } = canje.Visitante;
    public DateTime Fecha { get; } = canje.FechaCanje;
}
