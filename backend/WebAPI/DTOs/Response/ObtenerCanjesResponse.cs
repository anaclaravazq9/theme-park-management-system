namespace WebAPI.DTOs.Response;

public class ObtenerCanjesResponse(List<Dominio.Canje> canjes)
{
    public List<ObtenerCanjeResponse> Canjes { get; } = canjes.Select(c => new ObtenerCanjeResponse(c)).ToList();
}
