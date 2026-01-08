using Dominio;

namespace WebAPI.DTOs.Response;

public class CrearMantenimientoPreventivoResponse(MantenimientoPreventivo mantenimiento)
{
    public int Id { get; } = mantenimiento.Id;
    public DateTime FechaInicio { get; } = mantenimiento.FechaInicio;
    public int Duracion { get; } = mantenimiento.Duracion;
    public string Descripcion { get; } = mantenimiento.Descripcion;
}
