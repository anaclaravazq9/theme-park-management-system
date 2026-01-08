namespace WebAPI.DTOs.Response;

public class ReporteDeUsoResponse(List<(int IdAtraccion, string NombreAtraccion, int CantidadVisitas)> reporte)
{
    public List<ReporteDeUsoItem> Reporte { get; } = reporte.Select(i => new ReporteDeUsoItem(i.IdAtraccion, i.NombreAtraccion, i.CantidadVisitas)).ToList();
}
