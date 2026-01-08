using Dominio.Enums;
using IServicios;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/estrategias")]
[ApiController]
public class ControladorEstrategias(IServicioPuntuacion servicioPuntuacion) : Controller
{
    private readonly IServicioPuntuacion _servicioPuntuacion = servicioPuntuacion;

    [HttpPut]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<EstrategiaResponse> CambiarEstrategiaActiva([FromBody] CambiarEstrategiaActivaRequest estrategiaRequest)
    {
        var nuevaEstrategia = _servicioPuntuacion.CambiarEstrategiaActiva(estrategiaRequest.NombreEstrategia);
        return Ok(new EstrategiaResponse(nuevaEstrategia));
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<ObtenerEstrategiasResponse> ObtenerEstrategias([FromQuery] bool activa = false)
    {
        var estrategias = _servicioPuntuacion.ObtenerEstrategiasDisponibles(activa);
        return Ok(new ObtenerEstrategiasResponse(estrategias));
    }
}
