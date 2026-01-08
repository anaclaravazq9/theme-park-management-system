using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/incidencias")]
[ApiController]
public class ControladorIncidencias(IGestorAtracciones gestorAtracciones) : ControllerBase
{
    private readonly IGestorAtracciones _gestorAtracciones = gestorAtracciones;

    [HttpPost("{idAtraccion}")]
    [FiltroAutorizacion(TipoRol.Operador)]
    public ActionResult<CrearIncidenciaResponse> CrearIncidencia([FromRoute] int idAtraccion, CrearIncidenciaRequest incidenciaRequest)
    {
        var incidencia = incidenciaRequest.AEntidad();
        var incidenciaCreada = _gestorAtracciones.AgregarIncidencia(incidencia, idAtraccion);
        return Created(string.Empty, new CrearIncidenciaResponse(incidenciaCreada));
    }

    [HttpDelete("{idIncidencia}")]
    [FiltroAutorizacion(TipoRol.Operador)]
    public ActionResult EliminarIncidencia([FromRoute] int idIncidencia)
    {
        _gestorAtracciones.EliminarIncidencia(idIncidencia);
        return NoContent();
    }
}
