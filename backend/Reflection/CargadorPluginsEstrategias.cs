using System.Reflection;
using Excepciones;
using IPlugins;

namespace Reflection;

public static class CargadorPluginsEstrategias
{
    public static List<IEstrategiaPuntuacion> CargarPluginsEstrategias(string ruta)
    {
        var estrategias = new List<IEstrategiaPuntuacion>();

        ValidarRutaExistente(ruta);

        var archivosDll = Directory.GetFiles(ruta, "*.dll");
        foreach(var dll in archivosDll)
        {
            try
            {
                var instancia = CrearInstanciaDesdeDll(dll);
                estrategias.Add(instancia!);
            }
            catch
            {
                throw new ExcepcionDeNegocio($"El archivo '{dll}' no es un plugin válido o está duplicado.");
            }
        }

        return estrategias;
    }

    private static void ValidarRutaExistente(string ruta)
    {
        if(!Directory.Exists(ruta))
        {
            throw new ExcepcionNoEncontrado($"La carpeta de plugins '{ruta}' no existe.");
        }
    }

    private static IEstrategiaPuntuacion? CrearInstanciaDesdeDll(string dll)
    {
        var assembly = Assembly.LoadFrom(dll);

        var tipo = assembly.GetTypes()
            .FirstOrDefault(t =>
                t.IsClass &&
                !t.IsAbstract &&
                typeof(IEstrategiaPuntuacion).IsAssignableFrom(t));
        ValidarTipo(tipo, dll);

        return Activator.CreateInstance(tipo!) as IEstrategiaPuntuacion;
    }

    private static void ValidarTipo(Type? tipo, string dll)
    {
        if(tipo == null)
        {
            throw new ExcepcionDeNegocio(
                $"No se encontró una clase válida en {dll} con 'CalcularPuntos' y propiedad 'Tipo'.");
        }
    }
}
