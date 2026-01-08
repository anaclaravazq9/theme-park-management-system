using System.Net;
using Excepciones;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAPI.Filtros;

public class FiltroExcepciones : IExceptionFilter
{
    private readonly Dictionary<Type, ObjectResult> _errores = new()
    {
        { typeof (ExcepcionDeArgumento), _badRequest },
        { typeof (ExcepcionNoEncontrado), _notFound },
        { typeof (ExcepcionDeNegocio), _conflict },
        { typeof(KeyNotFoundException), _notFound },
        { typeof(ArgumentException), _badRequest },
        { typeof(InvalidOperationException), _conflict }
    };

    private static readonly ObjectResult _badRequest = new(new
    {
        Message = "Hubo un problema con los datos proporcionados",
        StatusCode = 400
    })
    { StatusCode = (int)HttpStatusCode.BadRequest };

    private static readonly ObjectResult _notFound = new(new
    {
        Message = "No se encontró el recurso solicitado",
        StatusCode = 404
    })
    { StatusCode = (int)HttpStatusCode.NotFound };

    private static readonly ObjectResult _conflict =
        new(new
        {
            Message = "La operación no es válida",
            StatusCode = 409
        })
        { StatusCode = (int)HttpStatusCode.Conflict };

    public void OnException(ExceptionContext contexto)
    {
        var tipoExcepcion = contexto.Exception.GetType();
        if(_errores.TryGetValue(tipoExcepcion, out var resultadoBase))
        {
            if(tipoExcepcion == typeof(ExcepcionDeArgumento) ||
               tipoExcepcion == typeof(ExcepcionNoEncontrado) ||
               tipoExcepcion == typeof(ExcepcionDeNegocio))
            {
                contexto.Result = new ObjectResult(new
                {
                    Message = contexto.Exception.Message,
                    StatusCode = resultadoBase.StatusCode
                })
                { StatusCode = resultadoBase.StatusCode };
            }
            else
            {
                contexto.Result = resultadoBase;
            }

            contexto.ExceptionHandled = true;
        }
        else
        {
            contexto.Result =
                new ObjectResult(new
                {
                    Message = "Ocurrió un error inesperado",
                    StatusCode = 500
                })
                { StatusCode = (int)HttpStatusCode.InternalServerError };
            contexto.ExceptionHandled = true;
        }
    }
}
