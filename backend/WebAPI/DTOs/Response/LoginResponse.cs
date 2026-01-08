using Dominio;

namespace WebAPI.DTOs.Response;

public class LoginResponse(Sesion sesion)
{
    public string Token { get; set; } = sesion.Token;
}
