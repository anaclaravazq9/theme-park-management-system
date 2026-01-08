using Dominio.Puntuaciones;
using Excepciones;
using IPlugins;
using Reflection;

namespace Servicios.Factories;

public static class EstrategiaPuntuacionFactory
{
    private static string _rutaPlugins = string.Empty;

    private static readonly Dictionary<string, Func<IEstrategiaPuntuacion>> _estrategiasBase
        = new()
        {
            { "Atracción", () => new PuntuacionPorAtraccion() },
            { "Combo", () => new PuntuacionCombo() },
            { "Evento", () => new PuntuacionPorEvento() }
        };

    private static Dictionary<string, Func<IEstrategiaPuntuacion>> _estrategias = new(_estrategiasBase);
    public static void ConfigurarRutaPlugins(string ruta)
    {
        _rutaPlugins = ruta;
        CargarPlugins();
    }

    public static IEstrategiaPuntuacion CrearEstrategiaPuntuacion(string nombreEstrategia)
    {
        CargarPlugins();
        if(!_estrategias.ContainsKey(nombreEstrategia))
        {
            throw new ExcepcionDeArgumento("Estrategia de puntuación no reconocida.");
        }

        return _estrategias[nombreEstrategia]();
    }

    public static List<string> ListarEstrategiasDisponibles()
    {
        CargarPlugins();
        return _estrategias.Keys.ToList();
    }

    public static IEstrategiaPuntuacion RecuperarInstanciaDeEstrategia(string nombreEstrategia)
    {
        CargarPlugins();
        if(!_estrategias.ContainsKey(nombreEstrategia))
        {
            return _estrategias["Atracción"](); // Estrategia por defecto, en caso de que se elimine un pugin por ej.
        }

        return _estrategias[nombreEstrategia]();
    }

    private static void CargarPlugins()
    {
        var estrategiasExternas = CargadorPluginsEstrategias.CargarPluginsEstrategias(_rutaPlugins);

        _estrategias = new(_estrategiasBase);

        foreach(var estrategia in estrategiasExternas)
        {
            var tipoEstrategia = estrategia.GetType();
            _estrategias[estrategia.Tipo] = () =>
                (IEstrategiaPuntuacion)Activator.CreateInstance(tipoEstrategia)!;
        }
    }
}
