using Dominio;

namespace WebAPI.DTOs.Request;
public class AutoregistrarUsuarioRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public Usuario AEntidad()
    {
        return Usuario.CrearVisitante(Nombre, Apellido, Email, Contrasena, FechaNacimiento);
    }
}
