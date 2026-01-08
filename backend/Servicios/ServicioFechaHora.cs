using Dominio.Configuraciones;
using IRepositorios;
using IServicios;
using Utilidades;

namespace Servicios;
public class ServicioFechaHora : IServicioFechaHora
{
    private readonly IRepositorio<ConfiguracionFechaHora> _repositorio;

    public ServicioFechaHora(IRepositorio<ConfiguracionFechaHora> repositorio)
    {
        _repositorio = repositorio;
        if(!_repositorio.Existe(e => true))
        {
            var fechaSistema = new ConfiguracionFechaHora();
            _repositorio.Agregar(fechaSistema);
        }
    }

    public DateTime ObtenerFechaActual()
    {
        var fechaSistema = _repositorio.ObtenerTodos().First();
        return fechaSistema.FechaYHoraActual();
    }

    public DateTime ConfigurarFechaHora(string fechaIngresada)
    {
        DateTime nuevaFecha = UtilidadFechaHoraParser.ConvertirStringAFecha(fechaIngresada);
        var fechaSistema = _repositorio.ObtenerTodos().First();
        fechaSistema.Configurar(nuevaFecha);
        _repositorio.Actualizar(fechaSistema);
        return nuevaFecha;
    }
}
