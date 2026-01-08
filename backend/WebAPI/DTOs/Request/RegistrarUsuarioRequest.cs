using Dominio;
using Dominio.Enums;

namespace WebAPI.DTOs.Request;

public class RegistrarUsuarioRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public virtual List<string> Roles { get; set; } = [];
    public DateTime? FechaNacimiento { get; set; }
    public string? Membresia { get; set; }

    public Usuario AEntidad()
    {
        var rolesEnum = Roles
            .Select(r => Enum.Parse<TipoRol>(r, ignoreCase: true)).ToList();
        var membresia = string.IsNullOrEmpty(Membresia) ? (NivelMembresia?)null : Enum.Parse<NivelMembresia>(Membresia, ignoreCase: true);
        return new Usuario(Nombre, Apellido, Email, Contrasena, rolesEnum, FechaNacimiento, membresia);
    }
}
