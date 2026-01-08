using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/eventos")]
[ApiController]
public class ControladorEventosEspeciales(IGestorEventosEspeciales gestorEventosEspeciales) : Controller
{
    private readonly IGestorEventosEspeciales _gestorEventosEspeciales = gestorEventosEspeciales;

    [HttpPost]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<CrearEventoEspecialResponse> CrearEventoEspecial([FromBody] CrearEventoEspecialRequest eventoEspecialRequest)
    {
        var evento = eventoEspecialRequest.AEntidad();
        var nuevoEvento = _gestorEventosEspeciales.CrearEventoEspecial(evento, eventoEspecialRequest.AtraccionesIncluidas);

        return Created(string.Empty, new CrearEventoEspecialResponse(nuevoEvento));
    }

    [HttpDelete("{id}")]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult EliminarEventoEspecial([FromRoute] int id)
    {
        _gestorEventosEspeciales.EliminarEventoEspecial(id);
        return NoContent();
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Administrador, TipoRol.Visitante)]
    public ActionResult<ObtenerEventosEspecialesResponse> ObtenerEventosNoFinalizados([FromQuery] bool noFinalizados = false)
    {
        var eventos = _gestorEventosEspeciales.ObtenerEventos(noFinalizados);
        return Ok(new ObtenerEventosEspecialesResponse(eventos));
    }
}
