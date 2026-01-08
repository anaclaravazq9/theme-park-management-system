using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/atracciones")]
[ApiController]
public class ControladorAtracciones(IGestorAtracciones gestorAtracciones) : Controller
{
    private readonly IGestorAtracciones _gestorAtracciones = gestorAtracciones;

    [HttpPost]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<CrearAtraccionResponse> CrearAtraccion([FromBody] CrearAtraccionRequest atraccionRequest)
    {
        var atraccion = atraccionRequest.AEntidad();
        var nuevaAtraccion = _gestorAtracciones.CrearAtraccion(atraccion);
        return Created(string.Empty, new CrearAtraccionResponse(nuevaAtraccion));
    }

    [HttpDelete("{id}")]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public IActionResult EliminarAtraccion([FromRoute] int id)
    {
        _gestorAtracciones.EliminarAtraccion(id);
        return NoContent();
    }

    [HttpPut("{id}")]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<ModificarAtraccionResponse> ModificarAtraccion([FromRoute] int id, [FromBody] ModificarAtraccionRequest atraccionRequest)
    {
        var atraccion = atraccionRequest.AEntidad();
        atraccion.Id = id;
        var atraccionModificada = _gestorAtracciones.ModificarAtraccion(atraccion);

        return Ok(new ModificarAtraccionResponse(atraccionModificada));
    }

    [HttpGet("{id}/aforo")]
    [FiltroAutorizacion(TipoRol.Operador)]
    public ActionResult<AforoAtraccionResponse> ObtenerAforoAtraccion([FromRoute] int id)
    {
        var (ocupados, libres) = _gestorAtracciones.ConsultarAforo(id);

        return Ok(new AforoAtraccionResponse(ocupados, libres));
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Administrador, TipoRol.Operador, TipoRol.Visitante)]
    public ActionResult<ObtenerAtraccionesResponse> ObtenerAtracciones()
    {
        var atracciones = _gestorAtracciones.ObtenerAtracciones();

        return Ok(new ObtenerAtraccionesResponse(atracciones));
    }
}
