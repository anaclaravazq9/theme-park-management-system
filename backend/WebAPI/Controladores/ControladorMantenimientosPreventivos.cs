using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/mantenimientos")]
[ApiController]
public class ControladorMantenimientosPreventivos(IGestorAtracciones gestorAtracciones) : ControllerBase
{
    private readonly IGestorAtracciones _gestorAtracciones = gestorAtracciones;

    [HttpPost("{idAtraccion}")]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<CrearMantenimientoPreventivoResponse> CrearMantenimientoPreventivo([FromRoute] int idAtraccion, CrearMantenimientoPreventivoRequest mantenimientoPreventivoRequest)
    {
        var mantenimientoPreventivo = mantenimientoPreventivoRequest.AEntidad();
        var mantenimientoPreventivoCreado = _gestorAtracciones.CrearMantenimientoPreventivo(mantenimientoPreventivo, idAtraccion);
        return Created(string.Empty, new CrearMantenimientoPreventivoResponse(mantenimientoPreventivoCreado));
    }
}
