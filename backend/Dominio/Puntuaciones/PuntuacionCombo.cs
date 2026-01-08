namespace Dominio.Puntuaciones;

public class PuntuacionCombo : EstrategiaPuntuacion
{
    public override string Tipo { get; set; }

    private const int _puntosPorVisita = 10;
    private const int _limiteMinutos = 30;
    private const int _bonusCombo = 20;

    public PuntuacionCombo()
    {
        Tipo = "Combo";
    }

    protected override int CalcularPuntosSegunEstrategia(Visita visitaCalculo, List<Visita> visitasPrevias)
    {
        var puntos = _puntosPorVisita;

        var visitasDelUsuario = visitasPrevias
            .Where(v => v.Visitante.Equals(visitaCalculo.Visitante) && v.HaFinalizado())
            .OrderBy(v => v.FechaYHoraIngreso).ToList();

        var limiteInferior = visitaCalculo.FechaYHoraIngreso.AddMinutes(-_limiteMinutos);
        var recientes = ObtenerVisitasEnCursoEnRango(visitasDelUsuario, limiteInferior, visitaCalculo.FechaYHoraIngreso);
        var atraccionesVisitadas = recientes.Select(v => v.AtraccionVisitada.Id).Distinct();

        if(atraccionesVisitadas.Any() && !atraccionesVisitadas.Contains(visitaCalculo.AtraccionVisitada.Id))
        {
            puntos += _bonusCombo;
        }

        return puntos;
    }

    private List<Visita> ObtenerVisitasEnCursoEnRango(List<Visita> visitas, DateTime fechaInicio, DateTime fechaFin)
    {
        return visitas.Where(v => v.FechaYHoraIngreso >= fechaInicio && v.FechaYHoraIngreso <= fechaFin).ToList();
    }
}
