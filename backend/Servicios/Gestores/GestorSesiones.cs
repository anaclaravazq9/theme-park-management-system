using Dominio;
using Dominio.Enums;
using Excepciones;
using IRepositorios;
using IServicios.IGestores;

namespace Servicios.Gestores;

public class GestorSesiones(IRepositorio<Sesion> repositorioSesiones, IRepositorio<Usuario> repositorioUsuarios) : IGestorSesiones
{
    private readonly IRepositorio<Sesion> _repositorioSesiones = repositorioSesiones;
    private readonly IRepositorio<Usuario> _repositorioUsuarios = repositorioUsuarios;

    public Sesion CrearSesion(string email, string contrasena)
    {
        var usuario = ObtenerUsuarioValido(email, contrasena);
        var nuevaSesion = new Sesion(usuario.Id);
        _repositorioSesiones.Agregar(nuevaSesion);
        return nuevaSesion;
    }

    public Sesion CerrarSesion(string token)
    {
        var sesion = ObtenerSesionValida(token);
        sesion.Activa = false;
        _repositorioSesiones.Actualizar(sesion);
        return sesion;
    }

    public bool TokenValido(string token)
    {
        return ObtenerUsuarioDeToken(token) != null;
    }

    public bool SesionAutorizada(string token, TipoRol rol)
    {
        var usuario = ObtenerUsuarioDeToken(token);
        return usuario != null && usuario.TieneRol(rol);
    }

    public Usuario ObtenerUsuarioPorToken(string token)
    {
        var usuario = ObtenerUsuarioDeToken(token);
        if(usuario == null)
        {
            throw new ExcepcionDeArgumento("Token inválido.");
        }

        return usuario;
    }

    private Usuario ObtenerUsuarioDeToken(string token)
    {
        var sesion = _repositorioSesiones.Obtener(s => s.Token == token && s.Activa);
        if(sesion == null)
        {
            return null;
        }

        return _repositorioUsuarios.Obtener(u => u.Id == sesion.UsuarioId);
    }

    private Sesion ObtenerSesionValida(string token)
    {
        var sesion = _repositorioSesiones.Obtener(s => s.Token == token && s.Activa);
        if(sesion == null)
        {
            throw new ExcepcionDeArgumento("Token inválido.");
        }

        return sesion;
    }

    private Usuario ObtenerUsuarioValido(string email, string contrasena)
    {
        var usuario = _repositorioUsuarios.Obtener(u => u.Email == email);
        if(usuario == null || !usuario.Autenticar(contrasena))
        {
            throw new ExcepcionDeArgumento("Credenciales inválidas.");
        }

        return usuario;
    }
}
