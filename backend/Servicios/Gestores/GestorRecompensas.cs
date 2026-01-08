using Dominio;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;

namespace Servicios.Gestores;

public class GestorRecompensas(
    IRepositorio<Recompensa> repoRecompensas,
    IRepositorio<Canje> repoCanjes, IRepositorio<Usuario> repoUsuarios,
    IServicioPuntuacion servicioPuntuacion,
    IServicioFechaHora servicioFechaHora) : IGestorRecompensas
{
    private readonly IRepositorio<Recompensa> _repoRecompensas = repoRecompensas;
    private readonly IRepositorio<Canje> _repoCanjes = repoCanjes;
    private readonly IRepositorio<Usuario> _repoUsuarios = repoUsuarios;
    private readonly IServicioPuntuacion _servicioPuntuacion = servicioPuntuacion;
    private readonly IServicioFechaHora _servicioFechaHora = servicioFechaHora;

    public Recompensa DarDeAlta(Recompensa nueva)
    {
        ValidarRecompensa(nueva);
        _repoRecompensas.Agregar(nueva);
        return nueva;
    }

    public Canje RealizarCanje(int recompensaId, Usuario usuarioAutenticado)
    {
        var recompensa = ObtenerRecompensa(recompensaId);

        ValidarRecompensaEnRepo(recompensa);

        var ahora = _servicioFechaHora.ObtenerFechaActual();

        ValidarPuntajeSuficiente(recompensa, usuarioAutenticado);
        ValidarMembresiaRequerida(recompensa, usuarioAutenticado);

        recompensa.DecrementarCantidadDisponible();
        _repoRecompensas.Actualizar(recompensa);

        var canje = new Canje(ahora, usuarioAutenticado, recompensa);
        _repoCanjes.Agregar(canje);

        RegistrarCanjeEnHistorialPuntuacion(ahora, recompensa, usuarioAutenticado.Id);

        return canje;
    }

    public Recompensa ObtenerRecompensa(int id)
    {
        var recompensa = _repoRecompensas.Obtener(r => r.Id == id);
        ValidarRecompensaEnRepo(recompensa);
        return recompensa;
    }

    public List<Recompensa> ObtenerRecompensas()
    {
        return _repoRecompensas.ObtenerTodos();
    }

    public List<Recompensa> ObtenerRecompensasDisponibles()
    {
        var recompensas = _repoRecompensas.ObtenerTodos(r => r.CantidadDisponible > 0);
        if(recompensas.Count == 0)
        {
            throw new ExcepcionNoEncontrado("No hay recompensas disponibles en este momento.");
        }

        return recompensas;
    }

    public List<Canje> ObtenerCanjes()
    {
        return _repoCanjes.ObtenerTodos();
    }

    public List<Canje> ObtenerCanjesDeUsuario(Usuario usuario)
    {
        if(usuario == null)
        {
            throw new ExcepcionDeArgumento("El usuario no puede ser nulo.");
        }

        return _repoCanjes.ObtenerTodos(c => c.Visitante.Id == usuario.Id);
    }

    private void RegistrarCanjeEnHistorialPuntuacion(DateTime fechaHoraActual, Recompensa recompensa, int idUsuarioAutenticado)
    {
        var usuarioAutenticado = ObtenerUsuarioExistente(idUsuarioAutenticado);
        var estrategiaActiva = _servicioPuntuacion.ObtenerEstrategiasDisponibles(true).FirstOrDefault();
        var costoFinal = recompensa.CostoPuntos * -1;
        usuarioAutenticado.AgregarRegistroPuntuacion(fechaHoraActual, costoFinal, $"Recompensa: {recompensa.Nombre}", estrategiaActiva!);
        _repoUsuarios.Actualizar(usuarioAutenticado);
    }

    private void ValidarRecompensa(Recompensa recompensa)
    {
        if(recompensa == null)
        {
            throw new ExcepcionDeArgumento("La recompensa no puede ser nula.");
        }
    }

    private void ValidarRecompensaEnRepo(Recompensa recompensa)
    {
        if(recompensa == null)
        {
            throw new ExcepcionNoEncontrado("No se encontró la recompensa.");
        }
    }

    private void ValidarPuntajeSuficiente(Recompensa recompensa, Usuario usuarioAutenticado)
    {
        var puntajeUsuario = usuarioAutenticado.ObtenerPuntos();
        if(puntajeUsuario < recompensa.CostoPuntos)
        {
            throw new ExcepcionDeNegocio("El usuario no tiene puntos suficientes para canjear esta recompensa.");
        }
    }

    private void ValidarMembresiaRequerida(Recompensa recompensa, Usuario usuarioAutenticado)
    {
        if(recompensa.NivelMembresiaRequerido.HasValue)
        {
            var nivelUsuario = usuarioAutenticado.Membresia;
            if(nivelUsuario < recompensa.NivelMembresiaRequerido.Value)
            {
                throw new ExcepcionDeNegocio("El usuario no cumple con el nivel de membresía requerido para canjear esta recompensa.");
            }
        }
    }

    private Usuario ObtenerUsuarioExistente(int idUsuario)
    {
        var usuario = _repoUsuarios.Obtener(u => u.Id == idUsuario);
        if(usuario == null)
        {
            throw new ExcepcionNoEncontrado("Usuario no encontrado.");
        }

        return usuario;
    }
}
