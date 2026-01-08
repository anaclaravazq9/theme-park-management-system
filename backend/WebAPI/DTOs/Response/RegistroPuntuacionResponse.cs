using Dominio.Puntuaciones;

namespace WebAPI.DTOs.Response;

public class RegistroPuntuacionResponse(RegistroPuntuacion registro)
{
    public DateTime Fecha { get; } = registro.Fecha;
    public int Puntos { get; } = registro.Puntos;
    public string Origen { get; } = registro.Origen;
    public string EstrategiaActiva { get; } = registro.EstrategiaActiva;
}
