using Dominio;
using Dominio.Enums;
using IServicios;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/usuarios")]
[ApiController]
public class ControladorUsuarios(IGestorUsuarios gestorUsuarios, IServicioPuntuacion servicioPuntuacion) : Controller
{
    private readonly IGestorUsuarios _gestorUsuarios = gestorUsuarios;
    private readonly IServicioPuntuacion _servicioPuntuacion = servicioPuntuacion;

    [HttpPost]
    [FiltroAutorizacion(TipoRol.Administrador)]
    public ActionResult<PerfilUsuarioResponse> RegistrarUsuario(RegistrarUsuarioRequest usuarioRequest)
    {
        var usuario = usuarioRequest.AEntidad();
        _gestorUsuarios.RegistrarUsuario(usuario);
        return Created(string.Empty, new PerfilUsuarioResponse(usuario));
    }

    [HttpPost("registro")]
    public ActionResult<PerfilUsuarioResponse> AutoregistrarUsuario([FromBody] AutoregistrarUsuarioRequest usuarioRequest)
    {
        var usuario = usuarioRequest.AEntidad();
        _gestorUsuarios.AutoregistrarUsuario(usuario);
        return Created(string.Empty, new PerfilUsuarioResponse(usuario));
    }

    [HttpPut]
    [FiltroAutorizacion(TipoRol.Visitante)]
    public ActionResult<PerfilUsuarioResponse> ModificarPerfil([FromBody] ModificarPerfilRequest usuarioRequest)
    {
        var usuarioActual = HttpContext.Items["usuario"] as Usuario;
        var usuario = usuarioRequest.AEntidad();
        usuario.Id = usuarioActual.Id;
        var usuarioModificado = _gestorUsuarios.ModificarPerfil(usuario, usuarioRequest.Contrasena);
        return Ok(new PerfilUsuarioResponse(usuarioModificado));
    }

    [HttpGet]
    [FiltroAutorizacion(TipoRol.Visitante, TipoRol.Administrador, TipoRol.Operador)]
    public ActionResult<PerfilUsuarioResponse> ObtenerPerfil()
    {
        var usuarioActual = HttpContext.Items["usuario"] as Usuario;
        return Ok(new PerfilUsuarioResponse(usuarioActual!));
    }

    [HttpGet("ranking")]
    [FiltroAutorizacion(TipoRol.Visitante, TipoRol.Administrador, TipoRol.Operador)]
    public ActionResult<RankingDiarioResponse> ObtenerRankingDiario()
    {
        var ranking = _servicioPuntuacion.CalcularRanking();
        return Ok(new RankingDiarioResponse(ranking));
    }

    [HttpGet("puntos")]
    [FiltroAutorizacion(TipoRol.Visitante)]
    public ActionResult<HistorialPuntuacionResponse> ConsultarHistorialPuntuacion()
    {
        var usuarioActual = HttpContext.Items["usuario"] as Usuario;
        var historial = _gestorUsuarios.ObtenerHistorialPuntuacion(usuarioActual.Id);
        return Ok(new HistorialPuntuacionResponse(historial));
    }
}
