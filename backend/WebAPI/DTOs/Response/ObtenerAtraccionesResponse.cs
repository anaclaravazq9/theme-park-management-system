using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerAtraccionesResponse(List<Atraccion> atracciones)
{
    public List<ObtenerAtraccionResponse> Atracciones { get; } =
        atracciones.Select(a => new ObtenerAtraccionResponse(a)).ToList();
}
