using Dominio.Enums;

namespace Dominio.Puntuaciones;

public class PuntuacionPorAtraccion : EstrategiaPuntuacion
{
    public override string Tipo { get; set; }

    private readonly IDictionary<TipoDeAtraccion, int> _puntosPorTipo = new Dictionary<TipoDeAtraccion, int>
    {
        { TipoDeAtraccion.MontanaRusa, 10 },
        { TipoDeAtraccion.Simulador, 8 },
        { TipoDeAtraccion.Espectaculo, 6 },
        { TipoDeAtraccion.ZonaInteractiva, 4 }
    };
    public PuntuacionPorAtraccion()
    {
        Tipo = "Atracción";
    }

    protected override int CalcularPuntosSegunEstrategia(Visita visitaCalculo, List<Visita> visitasPrevias)
    {
        return _puntosPorTipo[visitaCalculo.AtraccionVisitada.TipoDeAtraccion];
    }
}
