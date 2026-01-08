using Dominio.Puntuaciones;

namespace WebAPI.DTOs.Response;

public class HistorialPuntuacionResponse(List<RegistroPuntuacion> historialPuntuacion)
{
    public List<RegistroPuntuacionResponse> Historial { get; } = historialPuntuacion
        .Select(r => new RegistroPuntuacionResponse(r))
        .ToList();
}
