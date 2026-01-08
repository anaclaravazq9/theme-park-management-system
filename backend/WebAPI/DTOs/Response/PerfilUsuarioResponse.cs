using Dominio;

namespace WebAPI.DTOs.Response;

public class PerfilUsuarioResponse(Usuario usuario)
{
    public int Id { get; } = usuario.Id;
    public string Nombre { get; } = usuario.Nombre;
    public string Apellido { get; } = usuario.Apellido;
    public string Email { get; } = usuario.Email;
    public List<string> Roles { get; } = usuario.Roles.Select(r => r.ToString()).ToList();
    public Guid? Pulsera { get; } = usuario.Pulsera;
    public DateTime? FechaNacimiento { get; } = usuario.FechaNacimiento;
    public string? Membresia { get; } = usuario.Membresia?.ToString();

    public int Puntos { get; } = usuario.ObtenerPuntos();
}
