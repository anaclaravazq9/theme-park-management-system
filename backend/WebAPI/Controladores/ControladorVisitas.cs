using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/visitas")]
[ApiController]
public class ControladorVisitas(IGestorVisitas gestorVisitas) : Controller
{
    private readonly IGestorVisitas _gestorVisitas = gestorVisitas;

    [HttpPost]
    [FiltroAutorizacion(TipoRol.Operador)]
    public ActionResult<CrearVisitaResponse> CrearVisita([FromBody] VisitaRequest visitaRequest)
    {
        var visitaCreada = _gestorVisitas.RegistrarIngreso(visitaRequest.TipoIdentificador, visitaRequest.Identificador,
            visitaRequest.IdAtraccion);
        var respuesta = new CrearVisitaResponse(visitaCreada);
        return Created(string.Empty, respuesta);
    }

    [HttpPut]
    [FiltroAutorizacion(TipoRol.Operador)]
    public ActionResult<EgresoVisitaResponse> RegistrarEgreso([FromBody] VisitaRequest visitaRequest)
    {
        var visitaActualizada = _gestorVisitas.RegistrarEgreso(visitaRequest.TipoIdentificador,
            visitaRequest.Identificador,
            visitaRequest.IdAtraccion);
        var respuesta = new EgresoVisitaResponse(visitaActualizada);
        return Ok(respuesta);
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<ReporteDeUsoResponse> ObtenerReporteDeUsoAtracciones([FromQuery] DateTime? fechaInicio,
        [FromQuery] DateTime? fechaFin)
    {
        var reporte = _gestorVisitas.GenerarReporteUsoAtracciones(fechaInicio, fechaFin);
        var respuesta = new ReporteDeUsoResponse(reporte);
        return Ok(respuesta);
    }
}
