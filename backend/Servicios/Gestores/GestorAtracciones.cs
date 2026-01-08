using Dominio;
using Excepciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;

namespace Servicios.Gestores;

public class GestorAtracciones(IRepositorio<Atraccion> repositorioAtracciones, IRepositorio<EventoEspecial> repositorioEventosEspeciales, IRepositorio<MantenimientoPreventivo> repositorioMantenimientosPreventivos, IServicioFechaHora servicioFechaHora) : IGestorAtracciones
{
    private readonly IRepositorio<Atraccion> _repositorioAtracciones = repositorioAtracciones;
    private readonly IRepositorio<EventoEspecial> _repositorioEventosEspeciales = repositorioEventosEspeciales;
    private readonly IRepositorio<MantenimientoPreventivo> _repositorioMantenimientosPreventivos = repositorioMantenimientosPreventivos;
    private readonly IServicioFechaHora _servicioFechaHora = servicioFechaHora;

    public Atraccion CrearAtraccion(Atraccion atraccion)
    {
        ValidarAtraccionNueva(atraccion);
        _repositorioAtracciones.Agregar(atraccion);
        return atraccion;
    }

    public void EliminarAtraccion(int idAtraccion)
    {
        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == idAtraccion);
        ValidarAtraccionNoNula(atraccion);
        ValidarNoLaTengaNingunEventoActivo(atraccion);
        ValidarAtraccionSinVisitasActivas(atraccion);
        _repositorioAtracciones.Eliminar(atraccion);
    }

    public Atraccion ModificarAtraccion(Atraccion atraccionModificada)
    {
        ValidarAtraccionNoNula(atraccionModificada);
        ValidarNombreNoRepetido(atraccionModificada);
        var original = _repositorioAtracciones.Obtener(a => a.Id == atraccionModificada.Id);
        ValidarAtraccionNoNula(original);
        var ocupados = original.CapacidadMaxima - original.CapacidadLibre;
        ValidarCapacidadMaximaMayorOIgualAOcupados(atraccionModificada, ocupados);

        original.Actualizar(atraccionModificada);
        original.CapacidadLibre = atraccionModificada.CapacidadMaxima - ocupados;
        _repositorioAtracciones.Actualizar(original);
        return original;
    }

    public Incidencia AgregarIncidencia(Incidencia incidencia, int idAtraccion)
    {
        ValidarIncidenciaNoNula(incidencia);
        ValidarFechaIncidenciaMenorAActualSiNoEsTemporal(incidencia);
        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == idAtraccion);
        ValidarAtraccionNoNula(atraccion);

        atraccion.AgregarIncidenciaActiva(incidencia);
        _repositorioAtracciones.Actualizar(atraccion);
        return incidencia;
    }

    public void EliminarIncidencia(int idIncidencia)
    {
        var atraccion = _repositorioAtracciones.Obtener(a => a.IncidenciasActivas.Any(i => i.Id == idIncidencia));
        ValidarAtraccionNoNula(atraccion);
        var incidencia = atraccion.IncidenciasActivas.FirstOrDefault(i => i.Id == idIncidencia);

        if(incidencia == null)
        {
            throw new ExcepcionNoEncontrado("No se encontró la incidencia");
        }

        ValidarIncidenciaNoTemporal(incidencia);

        atraccion.EliminarIncidenciaActiva(incidencia);
        _repositorioAtracciones.Actualizar(atraccion);
    }

    public MantenimientoPreventivo CrearMantenimientoPreventivo(MantenimientoPreventivo mantenimiento, int idAtraccion)
    {
        ValidarMantenimientoNoNulo(mantenimiento);
        ValidarFechaMantenimientoFutura(mantenimiento);

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == idAtraccion);
        ValidarAtraccionNoNula(atraccion);
        var fechaFin = mantenimiento.ObtenerFechaFin();
        var descripcion = "incidencia temporal por mantenimiento preventivo, " + mantenimiento.Descripcion;
        var incidenciaTemporal = new Incidencia("Incidencia temporal", descripcion, mantenimiento.FechaInicio, fechaFin);
        AgregarIncidencia(incidenciaTemporal, idAtraccion);
        _repositorioMantenimientosPreventivos.Agregar(mantenimiento);
        return mantenimiento;
    }

    public (int Ocupados, int Libres) ConsultarAforo(int idAtraccion)
    {
        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == idAtraccion);
        ValidarAtraccionNoNula(atraccion);
        var ocupados = atraccion.CapacidadMaxima - atraccion.CapacidadLibre;
        var libres = atraccion.CapacidadLibre;
        return (ocupados, libres);
    }

    public List<Atraccion> ObtenerAtracciones()
    {
        return _repositorioAtracciones.ObtenerTodos();
    }

    private void ValidarAtraccionNueva(Atraccion atraccion)
    {
        ValidarAtraccionNoNula(atraccion);
        ValidarNombreNoRepetido(atraccion);
    }

    private void ValidarAtraccionNoNula(Atraccion atraccion)
    {
        if(atraccion == null)
        {
            throw new ExcepcionNoEncontrado("La atracción no existe.");
        }
    }

    private void ValidarNombreNoRepetido(Atraccion atraccion)
    {
        if(_repositorioAtracciones.Existe(a => a.Nombre == atraccion.Nombre && a.Id != atraccion.Id))
        {
            throw new ExcepcionDeNegocio("Ya existe una atracción con ese nombre.");
        }
    }

    private void ValidarNoLaTengaNingunEventoActivo(Atraccion atraccion)
    {
        var fechaActual = _servicioFechaHora.ObtenerFechaActual();
        var eventos = _repositorioEventosEspeciales.ObtenerTodos();
        var eventosActivos = eventos
            .Where(e => e.AtraccionesIncluidas.Any(a => a.Id == atraccion.Id) &&
                        e.EstaEnCursoEn(fechaActual))
            .ToList();
        if(eventosActivos.Any())
        {
            throw new ExcepcionDeNegocio("No se puede eliminar la atracción porque está en uso en un evento especial activo.");
        }
    }

    private void ValidarAtraccionSinVisitasActivas(Atraccion atraccion)
    {
        if(atraccion.CapacidadLibre < atraccion.CapacidadMaxima)
        {
            throw new ExcepcionDeNegocio("No se puede eliminar la atracción porque tiene visitas activas.");
        }
    }

    private void ValidarCapacidadMaximaMayorOIgualAOcupados(Atraccion atraccionModificada, int ocupados)
    {
        if(atraccionModificada.CapacidadMaxima < ocupados)
        {
            throw new ExcepcionDeNegocio("La nueva capacidad no puede ser menor a la cantidad de cupos ocupados.");
        }
    }

    private void ValidarIncidenciaNoNula(Incidencia? incidencia)
    {
        if(incidencia == null)
        {
            throw new ExcepcionDeArgumento("La incidencia no puede ser nula");
        }
    }

    private void ValidarFechaIncidenciaMenorAActualSiNoEsTemporal(Incidencia incidencia)
    {
        var fechaActual = _servicioFechaHora.ObtenerFechaActual();
        if(!incidencia.EsTemporal() && incidencia.Fecha > fechaActual)
        {
            throw new ExcepcionDeNegocio("La fecha de la incidencia no puede ser posterior a la actual.");
        }
    }

    private void ValidarFechaMantenimientoFutura(MantenimientoPreventivo mantenimiento)
    {
        if(mantenimiento.FechaInicio <= _servicioFechaHora.ObtenerFechaActual())
        {
            throw new ExcepcionDeArgumento("La fecha de inicio del mantenimiento debe ser futura.");
        }
    }

    private void ValidarIncidenciaNoTemporal(Incidencia incidencia)
    {
        if(incidencia.EsTemporal())
        {
            throw new ExcepcionDeNegocio("No se puede eliminar una incidencia temporal.");
        }
    }

    private void ValidarMantenimientoNoNulo(MantenimientoPreventivo? mantenimiento)
    {
        if(mantenimiento == null)
        {
            throw new ExcepcionDeArgumento("El manenimiento no puede ser nulo");
        }
    }
}
