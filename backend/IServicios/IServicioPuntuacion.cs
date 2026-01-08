using Dominio;
using IPlugins;

namespace IServicios;

public interface IServicioPuntuacion
{
    public List<string> ObtenerEstrategiasDisponibles(bool soloActiva);
    public IEstrategiaPuntuacion CambiarEstrategiaActiva(string nombreEstrategia);
    public List<(string Email, string Nombre, string Apellido, int Puntos)> CalcularRanking();
    public void AsignarPuntos(Visita visita);
}
