namespace WebAPI.DTOs.Response;

public class FechaHoraResponse(DateTime fechaHora)
{
    public DateTime FechaHora { get; set; } = fechaHora;
}
