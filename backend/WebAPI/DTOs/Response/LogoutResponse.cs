using Dominio;

namespace WebAPI.DTOs.Response;

public class LogoutResponse(Sesion sesion)
{
    public bool Activa { get; } = sesion.Activa;
}
