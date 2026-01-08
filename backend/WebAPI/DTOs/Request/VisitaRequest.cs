namespace WebAPI.DTOs.Request;

public class VisitaRequest
{
    public string TipoIdentificador { get; set; } = string.Empty;
    public Guid Identificador { get; set; }
    public int IdAtraccion { get; set; }
}
