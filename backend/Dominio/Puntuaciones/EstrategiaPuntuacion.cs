using System.Text.Json;
using IPlugins;

namespace Dominio.Puntuaciones;

public abstract class EstrategiaPuntuacion : IEstrategiaPuntuacion
{
    public abstract string Tipo { get; set; }
    public int CalcularPuntos(string jsonVisitaCalculo, string jsonVisitasPrevias)
    {
        var visitaCalculo = JsonSerializer.Deserialize<Visita>(jsonVisitaCalculo)!;
        var visitasPrevias = JsonSerializer.Deserialize<List<Visita>>(jsonVisitasPrevias)!;
        return CalcularPuntosSegunEstrategia(visitaCalculo, visitasPrevias);
    }

    protected abstract int CalcularPuntosSegunEstrategia(Visita visitaCalculo, List<Visita> visitasPrevias);
}
