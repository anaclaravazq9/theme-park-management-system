using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[ApiController]
[Route("api/recompensas")]
public class ControladorRecompensas(IGestorRecompensas gestorRecompensas) : Controller
{
    private readonly IGestorRecompensas _gestorRecompensas = gestorRecompensas;

    [HttpPost]
    [FiltroAutorizacion(TipoRol.Administrador, TipoRol.Operador)]
    public ActionResult<RecompensaResponse> CrearRecompensa([FromBody] CrearRecompensaRequest request)
    {
        var recompensa = request.AEntidad();
        _gestorRecompensas.DarDeAlta(recompensa);
        return Created(string.Empty, new RecompensaResponse(recompensa));
    }

    [HttpGet("{id}")]
    [FiltroAutorizacion(TipoRol.Visitante, TipoRol.Operador, TipoRol.Administrador)]

    public ActionResult<RecompensaResponse> ObtenerRecompensa([FromRoute] int id)
    {
        var recompensa = _gestorRecompensas.ObtenerRecompensa(id);
        return Ok(new RecompensaResponse(recompensa));
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Visitante, TipoRol.Operador, TipoRol.Administrador)]

    public ActionResult<ObtenerRecompensasResponse> ObtenerRecompensas([FromQuery] bool disponibles = false)
    {
        var recompensas = disponibles
            ? _gestorRecompensas.ObtenerRecompensasDisponibles()
            : _gestorRecompensas.ObtenerRecompensas();

        var response = new ObtenerRecompensasResponse(recompensas);
        return Ok(response);
    }
}
