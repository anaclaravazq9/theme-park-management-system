using System.Net;
using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace WebAPI.Filtros;

public class FiltroAutorizacion(params TipoRol[] roles) : Attribute, IAuthorizationFilter
{
    private const string HEADER_AUTORIZACION = "Authorization";
    private readonly TipoRol[] _roles = roles;

    public void OnAuthorization(AuthorizationFilterContext contexto)
    {
        contexto.Result = Autorizar(contexto);
    }

    private IActionResult? Autorizar(AuthorizationFilterContext contexto)
    {
        var token = contexto.HttpContext.Request.Headers[HEADER_AUTORIZACION];

        if(!TokenEsValido(token))
        {
            return NoAutenticado();
        }

        try
        {
            var gestorSesiones = ObtenerGestorSesiones(contexto);
            if(!gestorSesiones.TokenValido(token!))
            {
                return NoAutenticado();
            }

            var sesionAutorizada = _roles.Any(rol => gestorSesiones.SesionAutorizada(token!, rol));
            if(!sesionAutorizada)
            {
                return NoAutorizado();
            }

            contexto.HttpContext.Items.Add("usuario", gestorSesiones.ObtenerUsuarioPorToken(token!));
            return null;
        }
        catch(Exception)
        {
            return ErrorInterno();
        }
    }

    private bool TokenEsValido(StringValues token)
    {
        return !string.IsNullOrEmpty(token) && Guid.TryParse(token, out _);
    }

    private IGestorSesiones ObtenerGestorSesiones(AuthorizationFilterContext contexto)
    {
        var tipoServicio = typeof(IGestorSesiones);
        return contexto.HttpContext.RequestServices.GetService(tipoServicio) as IGestorSesiones;
    }

    private IActionResult NoAutenticado()
    {
        return new ObjectResult(new
        {
            Message = "No autenticado",
            StatusCode = 401
        })
        {
            StatusCode = (int)HttpStatusCode.Unauthorized
        };
    }

    private IActionResult NoAutorizado()
    {
        return new ObjectResult(new
        {
            Message = "No autorizado",
            StatusCode = 403
        })
        {
            StatusCode = (int)HttpStatusCode.Forbidden
        };
    }

    private IActionResult ErrorInterno()
    {
        return new ObjectResult(new
        {
            Message = "Error interno del servidor",
            StatusCode = 500
        })
        {
            StatusCode = (int)HttpStatusCode.InternalServerError
        };
    }
}
