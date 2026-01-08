using Dominio;
using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[ApiController]
[Route("api/canjes")]
public class ControladorCanjes(IGestorRecompensas gestorRecompensas) : Controller
{
    private readonly IGestorRecompensas _gestorRecompensas = gestorRecompensas;

    [HttpPost]
    [FiltroAutorizacion(TipoRol.Visitante)]
    public ActionResult<CrearCanjeResponse> CrearCanje([FromBody] CrearCanjeRequest request)
    {
        var usuario = HttpContext.Items["usuario"] as Usuario;
        var canje = _gestorRecompensas.RealizarCanje(request.IdRecompensa, usuario!);
        return Created(string.Empty, new CrearCanjeResponse(canje));
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Visitante)]
    public ActionResult<ObtenerCanjesResponse> ObtenerCanjes()
    {
        var usuario = HttpContext.Items["usuario"] as Usuario;
        var canjes = _gestorRecompensas.ObtenerCanjesDeUsuario(usuario!);
        var response = new ObtenerCanjesResponse(canjes);
        return Ok(response);
    }
}
