using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerEventosEspecialesResponse(List<EventoEspecial> eventosEspeciales)
{
    public List<ObtenerEventoEspecialResponse> EventosEspeciales { get; } = eventosEspeciales.Select(e => new ObtenerEventoEspecialResponse(e)).ToList();
}
