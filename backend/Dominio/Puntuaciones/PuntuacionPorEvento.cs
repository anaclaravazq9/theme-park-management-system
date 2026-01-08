namespace Dominio.Puntuaciones;

public class PuntuacionPorEvento : EstrategiaPuntuacion
{
    public override string Tipo { get; set; }
    private const int _puntosPorVisita = 10;
    private const int _multiplicador = 2;

    public PuntuacionPorEvento()
    {
        Tipo = "Evento";
    }

    protected override int CalcularPuntosSegunEstrategia(Visita visitaCalculo, List<Visita> visitasPrevias)
    {
        if(visitaCalculo.FueDuranteEventoEspecial)
        {
            return _puntosPorVisita * _multiplicador;
        }

        return _puntosPorVisita;
    }
}
