namespace WebAPI.DTOs.Response;

public class ObtenerEstrategiasResponse(List<string> estrategiasDisponibles)
{
    public List<string> Estrategias { get; } = estrategiasDisponibles;
}
