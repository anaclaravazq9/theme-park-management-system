using Dominio;
using Dominio.Puntuaciones;

namespace IServicios.IGestores;

public interface IGestorUsuarios
{
    public Usuario AutoregistrarUsuario(Usuario nuevoUsuario);
    public Usuario RegistrarUsuario(Usuario nuevoUsuario);
    public Usuario ModificarPerfil(Usuario usuarioModificado, string contrasena);
    public List<RegistroPuntuacion> ObtenerHistorialPuntuacion(int idUsuario);
}
