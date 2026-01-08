using Dominio;
using Dominio.Enums;

namespace IServicios.IGestores;

public interface IGestorSesiones
{
    public Sesion CrearSesion(string email, string contrasena);
    public Sesion CerrarSesion(string token);
    public bool TokenValido(string token);
    public bool SesionAutorizada(string token, TipoRol rol);
    public Usuario ObtenerUsuarioPorToken(string token);
}
