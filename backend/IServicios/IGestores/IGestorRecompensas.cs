using Dominio;

namespace IServicios.IGestores;

public interface IGestorRecompensas
{
    Recompensa DarDeAlta(Recompensa nueva);
    Canje RealizarCanje(int recompensaId, Usuario usuarioAutenticado);
    Recompensa ObtenerRecompensa(int id);
    List<Recompensa> ObtenerRecompensas();
    List<Recompensa> ObtenerRecompensasDisponibles();
    List<Canje> ObtenerCanjes();
    List<Canje> ObtenerCanjesDeUsuario(Usuario usuario);
}
