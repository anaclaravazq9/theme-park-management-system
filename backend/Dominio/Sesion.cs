namespace Dominio;

public class Sesion
{
    public int Id { get; set; }
    public int UsuarioId { get; private set; }
    public string Token { get; private set; }
    public bool Activa { get; set; } = true;

    public Sesion()
    {
        // Constructor para EFCore
        Token = string.Empty;
    }

    public Sesion(int usuarioId)
    {
        UsuarioId = usuarioId;
        Token = Guid.NewGuid().ToString();
    }
}
