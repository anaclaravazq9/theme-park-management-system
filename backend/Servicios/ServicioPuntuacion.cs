using System.Text.Json;
using Dominio;
using Dominio.Configuraciones;
using Dominio.Enums;
using Excepciones;
using IPlugins;
using IRepositorios;
using IServicios;
using Servicios.Factories;

namespace Servicios;

public class ServicioPuntuacion : IServicioPuntuacion
{
    private readonly IRepositorio<ConfiguracionEstrategiaPuntuacion> _repositorioEstrategia;
    private readonly IRepositorio<Visita> _repositorioVisitas;
    private readonly IRepositorio<Usuario> _repositorioUsuarios;
    private readonly IServicioFechaHora _servicioFechaHora;
    private IEstrategiaPuntuacion _estrategiaActiva = default!;

    public ServicioPuntuacion(
        IRepositorio<ConfiguracionEstrategiaPuntuacion> repositorioEstrategia,
        IRepositorio<Visita> repositorioVisitas,
        IRepositorio<Usuario> repositorioUsuarios, IServicioFechaHora servicioFechaHora)
    {
        _repositorioEstrategia = repositorioEstrategia;
        _repositorioVisitas = repositorioVisitas;
        _repositorioUsuarios = repositorioUsuarios;
        _servicioFechaHora = servicioFechaHora;

        InicializarEstrategia();
    }

    public List<string> ObtenerEstrategiasDisponibles(bool soloActiva)
    {
        if(soloActiva)
        {
            return [_estrategiaActiva.Tipo];
        }

        return EstrategiaPuntuacionFactory.ListarEstrategiasDisponibles();
    }

    public IEstrategiaPuntuacion CambiarEstrategiaActiva(string nombreEstrategia)
    {
        var nuevaEstrategia = EstrategiaPuntuacionFactory.CrearEstrategiaPuntuacion(nombreEstrategia);

        var configuracionActual = _repositorioEstrategia.ObtenerTodos().First();

        configuracionActual.CambiarConfiguracionEstrategia(nombreEstrategia, _servicioFechaHora.ObtenerFechaActual());
        _repositorioEstrategia.Actualizar(configuracionActual);

        _estrategiaActiva = nuevaEstrategia;

        return _estrategiaActiva;
    }

    public List<(string Email, string Nombre, string Apellido, int Puntos)> CalcularRanking()
    {
        var fechaActual = _servicioFechaHora.ObtenerFechaActual().Date;

        var ranking = new List<(string Email, string Nombre, string Apellido, int Puntos)>();

        var visitantes = _repositorioUsuarios.ObtenerTodos().Where(u => u.TieneRol(TipoRol.Visitante));
        foreach(var visitante in visitantes)
        {
            var puntosAcumulados = visitante.ObtenerPuntosGanadosPorDia(fechaActual);
            if(puntosAcumulados > 0)
            {
                ranking.Add((visitante.Email, visitante.Nombre, visitante.Apellido, puntosAcumulados));
            }
        }

        return ranking
            .OrderByDescending(u => u.Puntos)
            .Take(10)
            .ToList();
    }

    public void AsignarPuntos(Visita visita)
    {
        var puntos = CalcularPuntos(visita);

        var visitante = _repositorioUsuarios.Obtener(u => u.Id == visita.Visitante.Id);

        var origenPuntos = visita.FueDuranteEventoEspecial
            ? $"Atracción: {visita.AtraccionVisitada.Nombre} (Durante evento especial)"
            : $"Atracción: {visita.AtraccionVisitada.Nombre}";

        visitante.AgregarRegistroPuntuacion(
            visita.FechaYHoraEgreso!.Value,
            puntos,
            origenPuntos,
            _estrategiaActiva.Tipo);

        _repositorioUsuarios.Actualizar(visitante);
    }

    private void InicializarEstrategia()
    {
        if(!_repositorioEstrategia.ObtenerTodos().Any())
        {
            var estrategiaPorDefecto = new ConfiguracionEstrategiaPuntuacion(_servicioFechaHora.ObtenerFechaActual());
            _repositorioEstrategia.Agregar(estrategiaPorDefecto);
        }

        var nombreEstrategiaActiva = _repositorioEstrategia.ObtenerTodos().First().NombreEstrategiaActiva;
        _estrategiaActiva = EstrategiaPuntuacionFactory.RecuperarInstanciaDeEstrategia(nombreEstrategiaActiva);

        ValidarEstrategiaActivaEnRepositorio();
    }

    private void ValidarEstrategiaActivaEnRepositorio()
    {
        var configuracionActual = _repositorioEstrategia.ObtenerTodos().First();
        if(_estrategiaActiva.Tipo != configuracionActual.NombreEstrategiaActiva)
        {
            // hubo un error de carga del plugin y se cambió la estrategia a la default
            configuracionActual.CambiarConfiguracionEstrategia(_estrategiaActiva.Tipo, _servicioFechaHora.ObtenerFechaActual());
            _repositorioEstrategia.Actualizar(configuracionActual);
        }
    }

    private int CalcularPuntos(Visita visita)
    {
        ValidarVisitaFinalizada(visita);
        var visitasPrevias = _repositorioVisitas
            .ObtenerTodos(v => v.Visitante.Id == visita.Visitante.Id && v.Id != visita.Id)
            .Where(v => v.HaFinalizado())
            .ToList();

        var jsonVisita = JsonSerializer.Serialize(visita);
        var jsonVisitasPrevias = JsonSerializer.Serialize(visitasPrevias);
        return _estrategiaActiva.CalcularPuntos(jsonVisita, jsonVisitasPrevias);
    }

    private void ValidarVisitaFinalizada(Visita visita)
    {
        if(!visita.HaFinalizado())
        {
            throw new ExcepcionDeNegocio("No se puede asignar puntos correspondientes a una visita en curso");
        }
    }
}
