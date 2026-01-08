using IServicios;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace WebAPI.Controladores;

[ApiController]
[Route("api/fecha")]
public class ControladorFechaHoraActual(IServicioFechaHora servicioFechaHora) : Controller
{
    private readonly IServicioFechaHora _servicioFechaHora = servicioFechaHora;

    [HttpGet]
    public ActionResult<FechaHoraResponse> ObtenerFechaHoraActual()
    {
        var fechaHoraActual = _servicioFechaHora.ObtenerFechaActual();
        return Ok(new FechaHoraResponse(fechaHoraActual));
    }

    [HttpPut]
    public IActionResult ConfigurarFechaHoraActual([FromBody] FechaHoraRequest request)
    {
        var fechaConfigurada = _servicioFechaHora.ConfigurarFechaHora(request.FechaHora);
        return Ok(new FechaHoraResponse(fechaConfigurada));
    }
}
