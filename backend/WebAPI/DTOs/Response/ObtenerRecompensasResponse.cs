using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerRecompensasResponse(List<Recompensa> recompensas)
{
    public List<RecompensaResponse> Recompensas { get; } = recompensas.Select(r => new RecompensaResponse(r)).ToList();
}
