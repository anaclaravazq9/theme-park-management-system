using Dominio;
using Dominio.Enums;
using Dominio.Puntuaciones;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;

namespace Servicios.Gestores;

public class GestorUsuarios(IRepositorio<Usuario> repositorioUsuarios, IServicioFechaHora servicioFechaHora) : IGestorUsuarios
{
    private readonly IRepositorio<Usuario> _repositorioUsuarios = repositorioUsuarios;
    private readonly IServicioFechaHora _servicioFechaHora = servicioFechaHora;

    public Usuario AutoregistrarUsuario(Usuario nuevoUsuario)
    {
        ValidarMailNoRepetido(nuevoUsuario.Email);
        ValidarFechaNacimiento(nuevoUsuario.FechaNacimiento);
        ValidarVisitante(nuevoUsuario);

        _repositorioUsuarios.Agregar(nuevoUsuario);
        return nuevoUsuario;
    }

    public Usuario RegistrarUsuario(Usuario nuevoUsuario)
    {
        ValidarMailNoRepetido(nuevoUsuario.Email);
        ValidarFechaNacimiento(nuevoUsuario.FechaNacimiento);

        _repositorioUsuarios.Agregar(nuevoUsuario);
        return nuevoUsuario;
    }

    public Usuario ModificarPerfil(Usuario usuarioModificado, string contrasena)
    {
        var usuarioOriginal = ObtenerUsuarioExistente(usuarioModificado.Id);
        ValidarEmailDuplicado(usuarioModificado);
        ValidarFechaNacimiento(usuarioModificado.FechaNacimiento);

        usuarioOriginal.Actualizar(usuarioModificado, contrasena);
        _repositorioUsuarios.Actualizar(usuarioOriginal);

        return usuarioOriginal;
    }

    public List<RegistroPuntuacion> ObtenerHistorialPuntuacion(int idUsuario)
    {
        var usuario = ObtenerUsuarioExistente(idUsuario);
        return usuario.HistorialPuntuacion.ToList();
    }

    private Usuario ObtenerUsuarioExistente(int idUsuario)
    {
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == idUsuario);
        if(usuario == null)
        {
            throw new ExcepcionNoEncontrado("Usuario no encontrado.");
        }

        return usuario;
    }

    private void ValidarEmailDuplicado(Usuario usuarioModificado)
    {
        if(_repositorioUsuarios.Existe(u => u.Id != usuarioModificado.Id && u.Email == usuarioModificado.Email))
        {
            throw new ExcepcionDeNegocio("Ya existe un usuario con ese email.");
        }
    }

    private void ValidarMailNoRepetido(string email)
    {
        if(_repositorioUsuarios.Existe(u => u.Email == email))
        {
            throw new ExcepcionDeNegocio("El email ya está registrado.");
        }
    }

    private void ValidarFechaNacimiento(DateTime? fechaNacimiento)
    {
        if(fechaNacimiento > _servicioFechaHora.ObtenerFechaActual().Date)
        {
            throw new ExcepcionDeArgumento("La fecha de nacimiento no puede ser en el futuro.");
        }
    }

    private void ValidarVisitante(Usuario usuario)
    {
        if(!(usuario.TieneRol(TipoRol.Visitante) && usuario.Roles.Count == 1))
        {
            throw new ExcepcionDeNegocio("Solo se pueden autoregistrar visitantes.");
        }
    }
}
