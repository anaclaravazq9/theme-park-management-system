using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;
using WebAPI.Filtros;

namespace WebAPI.Controladores;

[Route("api/sesiones")]
[ApiController]
public class ControladorSesiones(IGestorSesiones gestorSesiones) : Controller
{
    private readonly IGestorSesiones _gestorSesiones = gestorSesiones;

    [HttpPost]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest loginRequest)
    {
        var sesion = _gestorSesiones.CrearSesion(loginRequest.Email, loginRequest.Contrasena);
        return Ok(new LoginResponse(sesion));
    }

    [HttpPut]
    [FiltroAutorizacion(TipoRol.Visitante, TipoRol.Operador, TipoRol.Administrador)]
    public ActionResult Logout()
    {
        var token = HttpContext.Request.Headers["Authorization"].ToString();
        var sesion = _gestorSesiones.CerrarSesion(token);
        return Ok(new LogoutResponse(sesion));
    }
}
