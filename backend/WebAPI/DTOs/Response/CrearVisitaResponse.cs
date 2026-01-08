using Dominio;

namespace WebAPI.DTOs.Response;

public class CrearVisitaResponse(Visita visita)
{
    public int Id { get; } = visita.Id;
    public DateTime FechaYHoraIngreso { get; } = visita.FechaYHoraIngreso;
    public string Visitante { get; } = $"{visita.Visitante.Nombre} {visita.Visitante.Apellido} ({visita.Visitante.Email})";
    public int AtraccionVisitada { get; } = visita.AtraccionVisitada.Id;
    public bool FueDuranteEventoEspecial { get; } = visita.FueDuranteEventoEspecial;
}
