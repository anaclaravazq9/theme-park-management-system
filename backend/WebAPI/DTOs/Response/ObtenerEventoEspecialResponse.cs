using Dominio;

namespace WebAPI.DTOs.Response;

public class ObtenerEventoEspecialResponse(EventoEspecial eventoEspecial)
{
    public int Id { get; } = eventoEspecial.Id;
    public string Nombre { get; } = eventoEspecial.Nombre;
    public DateTime FechaInicio { get; } = eventoEspecial.FechaYHoraInicio;
    public DateTime FechaFin { get; } = eventoEspecial.FechaYHoraFin;
    public int Aforo { get; } = eventoEspecial.Aforo;
    public int CuposDisponibles { get; } = eventoEspecial.CuposDisponibles;
    public int CostoAdicional { get; } = eventoEspecial.CostoAdicional;
    public List<ObtenerAtraccionResponse> AtraccionesIncluidas { get; } = new ObtenerAtraccionesResponse(eventoEspecial.AtraccionesIncluidas.ToList()).Atracciones;
}
