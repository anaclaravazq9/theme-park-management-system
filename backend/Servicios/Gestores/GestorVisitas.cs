using Dominio;
using Dominio.Enums;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;

namespace Servicios.Gestores;

public class GestorVisitas(IRepositorio<Visita> repositorioVisitas, IRepositorio<Atraccion> repositorioAtracciones,
    IRepositorio<Usuario> repositorioUsuarios, IRepositorio<EventoEspecial> repositorioEventos, IServicioFechaHora servicioFechaHora, IServicioPuntuacion servicioPuntuacion) : IGestorVisitas
{
    private readonly IRepositorio<Visita> _repositorioVisitas = repositorioVisitas;
    private readonly IRepositorio<Atraccion> _repositorioAtracciones = repositorioAtracciones;
    private readonly IRepositorio<Usuario> _repositorioUsuarios = repositorioUsuarios;
    private readonly IRepositorio<EventoEspecial> _repositorioEventos = repositorioEventos;
    private readonly IServicioFechaHora _servicioFechaHora = servicioFechaHora;
    private readonly IServicioPuntuacion _servicioPuntuacion = servicioPuntuacion;

    public Visita RegistrarIngreso(string tipoIdentificador, Guid identificador, int idAtraccion)
    {
        if(tipoIdentificador == "Ticket")
        {
            return RegistrarIngresoConTicket(identificador, idAtraccion);
        }

        if(tipoIdentificador == "Pulsera")
        {
            return RegistrarIngresoConPulsera(identificador, idAtraccion);
        }

        throw new ExcepcionDeArgumento("Tipo de identificador no válido.");
    }

    public Visita RegistrarEgreso(string tipoIdentificador, Guid identificador, int idAtraccion)
    {
        if(tipoIdentificador == "Ticket")
        {
            return RegistrarEgresoConTicket(identificador, idAtraccion);
        }

        if(tipoIdentificador == "Pulsera")
        {
            return RegistrarEgresoConPulsera(identificador, idAtraccion);
        }

        throw new ExcepcionDeArgumento("Tipo de identificador no válido.");
    }

    public List<(int IdAtraccion, string NombreAtraccion, int CantidadVisitas)> GenerarReporteUsoAtracciones(DateTime? fechaInicio,
        DateTime? fechaFin)
    {
        var inicioReporte = fechaInicio ?? DateTime.MinValue;
        var finReporte = fechaFin ?? _servicioFechaHora.ObtenerFechaActual();

        ValidarFechasReporte(inicioReporte, finReporte);

        var reporte = new List<(int IdAtraccion, string NombreAtraccion, int CantidadVisitas)>();
        foreach(var atraccion in _repositorioAtracciones.ObtenerTodos())
        {
            var visitasValidasDeAtraccion = _repositorioVisitas.ObtenerTodos().Where(v => v.CorrespondeAAtraccion(atraccion.Id) &&
                                                                   v.ComenzoEnRango(inicioReporte, finReporte));
            var cantidadVisitas = visitasValidasDeAtraccion.Count();
            reporte.Add((atraccion.Id, atraccion.Nombre, cantidadVisitas));
        }

        return reporte;
    }

    private Visita RegistrarIngresoConTicket(Guid qr, int idAtraccion)
    {
        var usuarios = _repositorioUsuarios.ObtenerTodos();
        var usuario = usuarios.Where(u => u.TieneRol(TipoRol.Visitante) && u.TieneTicket(qr)).FirstOrDefault();
        ValidarUsuarioExistente(usuario!);
        var ticket = usuario.ObtenerTicketPorQr(qr);
        return ProcesarIngreso(usuario, ticket, idAtraccion, _servicioFechaHora.ObtenerFechaActual());
    }

    private Visita RegistrarIngresoConPulsera(Guid pulsera, int idAtraccion)
    {
        var fechaYHoraActual = _servicioFechaHora.ObtenerFechaActual();
        var usuario = _repositorioUsuarios.Obtener(u => u.Pulsera == pulsera);
        ValidarUsuarioExistente(usuario);
        var ticket = usuario.ObtenerTicketValido(idAtraccion, fechaYHoraActual);

        return ProcesarIngreso(usuario, ticket, idAtraccion, fechaYHoraActual);
    }

    private Visita ProcesarIngreso(Usuario usuario, Ticket ticket, int idAtraccion, DateTime fechaYHoraActual)
    {
        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == idAtraccion);
        ValidarAtraccionExistente(atraccion);

        ValidarUsuarioNoTieneVisitasActivas(usuario);

        ValidarIncidenciasDeAtraccion(atraccion, fechaYHoraActual);

        var fueDuranteEventoEspecial = HayEventoActivoParaAtraccion(idAtraccion, fechaYHoraActual);

        var visita = new Visita(fechaYHoraActual, usuario, atraccion, ticket, fueDuranteEventoEspecial);
        atraccion.OcuparCupo();

        _repositorioVisitas.Agregar(visita);
        _repositorioAtracciones.Actualizar(atraccion);
        return visita;
    }

    private Visita RegistrarEgresoConTicket(Guid qr, int idAtraccion)
    {
        var visitantes = _repositorioUsuarios.ObtenerTodos().Where(u => u.TieneRol(TipoRol.Visitante));
        var usuario = visitantes.FirstOrDefault(u => u.TieneTicket(qr));
        ValidarUsuarioExistente(usuario!);
        return ProcesarEgreso(usuario!, idAtraccion);
    }

    private Visita RegistrarEgresoConPulsera(Guid pulsera, int idAtraccion)
    {
        var usuario = _repositorioUsuarios.Obtener(u => u.Pulsera == pulsera);
        ValidarUsuarioExistente(usuario);
        return ProcesarEgreso(usuario, idAtraccion);
    }

    private Visita ProcesarEgreso(Usuario usuario, int idAtraccion)
    {
        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == idAtraccion);
        ValidarAtraccionExistente(atraccion);
        var visita = ObtenerYValidarExistenciaVisitaActiva(usuario, idAtraccion);

        visita.RegistrarEgreso(_servicioFechaHora.ObtenerFechaActual());
        atraccion.LiberarCupo();

        _repositorioVisitas.Actualizar(visita);
        _repositorioAtracciones.Actualizar(atraccion);

        _servicioPuntuacion.AsignarPuntos(visita);

        return visita;
    }

    private Visita ObtenerYValidarExistenciaVisitaActiva(Usuario usuario, int idAtraccion)
    {
        var visitasDelUsuario = _repositorioVisitas.ObtenerTodos(v => v.Visitante.Id == usuario.Id);
        var visita = visitasDelUsuario.Where(v => !v.HaFinalizado() && v.CorrespondeAAtraccion(idAtraccion)).FirstOrDefault();

        if(visita == null)
        {
            throw new ExcepcionDeNegocio("No se encontró una visita activa para el usuario en la atracción especificada.");
        }

        return visita;
    }

    private void ValidarUsuarioNoTieneVisitasActivas(Usuario usuario)
    {
        var visitas = _repositorioVisitas.ObtenerTodos(v => v.Visitante.Id == usuario.Id);
        if(visitas.Any(v => !v.HaFinalizado()))
        {
            throw new ExcepcionDeNegocio("El usuario ya tiene una visita en curso.");
        }
    }

    private bool HayEventoActivoParaAtraccion(int idAtraccion, DateTime fechaYHoraActual)
    {
        var eventos = _repositorioEventos.ObtenerTodos();
        return eventos.Any(e => e.EstaEnCursoEn(fechaYHoraActual) && e.ContieneAtraccion(idAtraccion));
    }

    private void ValidarUsuarioExistente(Usuario usuario)
    {
        if(usuario == null)
        {
            throw new ExcepcionNoEncontrado("No se encontró un usuario con el identificador.");
        }
    }

    private void ValidarAtraccionExistente(Atraccion atraccion)
    {
        if(atraccion == null)
        {
            throw new ExcepcionNoEncontrado("La atracción no existe.");
        }
    }

    private void ValidarFechasReporte(DateTime fechaInicio, DateTime fechaFin)
    {
        ValidarFechasNoFuturas(fechaInicio, fechaFin);
        ValidarInicioMenorAFin(fechaInicio, fechaFin);
    }

    private void ValidarFechasNoFuturas(DateTime fechaInicio, DateTime fechaFin)
    {
        var fechaActual = _servicioFechaHora.ObtenerFechaActual();
        if(fechaInicio > fechaActual || fechaFin > fechaActual)
        {
            throw new ExcepcionDeArgumento("No se puede calcular un reporte para fechas futuras.");
        }
    }

    private void ValidarInicioMenorAFin(DateTime fechaInicio, DateTime fechaFin)
    {
        if(fechaInicio > fechaFin)
        {
            throw new ExcepcionDeArgumento("La fecha de inicio no puede ser posterior a la fecha de fin.");
        }
    }

    private void ValidarIncidenciasDeAtraccion(Atraccion atraccion, DateTime fechaYHoraActual)
    {
        foreach(var incidencia in atraccion.IncidenciasActivas)
        {
            if(!incidencia.EsTemporal())
            {
                throw new ExcepcionDeNegocio("La atracción tiene incidencias activas.");
            }

            if(incidencia.EstaActivaEn(fechaYHoraActual))
            {
                throw new ExcepcionDeNegocio("La atracción tiene incidencias activas temporales en curso.");
            }
        }
    }
}
