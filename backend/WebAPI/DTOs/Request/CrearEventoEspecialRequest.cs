using Dominio;

namespace WebAPI.DTOs.Request;

public class CrearEventoEspecialRequest
{
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public int Aforo { get; set; }
    public int CostoAdicional { get; set; }
    public List<int> AtraccionesIncluidas { get; set; } = [];

    public EventoEspecial AEntidad()
    {
        return new EventoEspecial(Nombre, FechaInicio, Aforo, CostoAdicional);
    }
}
