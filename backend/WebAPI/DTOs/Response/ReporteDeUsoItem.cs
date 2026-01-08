namespace WebAPI.DTOs.Response;

public class ReporteDeUsoItem(int idAtraccion, string nombreAtraccion, int cantidadVisitas)
{
    public int IdAtraccion { get; } = idAtraccion;
    public string NombreAtraccion { get; } = nombreAtraccion;
    public int CantidadVisitas { get; } = cantidadVisitas;
}
