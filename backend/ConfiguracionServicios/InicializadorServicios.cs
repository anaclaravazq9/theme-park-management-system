using System.Diagnostics.CodeAnalysis;
using Servicios.Factories;

namespace ServiciosFactory;

public static class InicializadorServicios
{
    [ExcludeFromCodeCoverage]
    public static void ConfigurarPlugins()
    {
        var rutaActual = Directory.GetCurrentDirectory();
        var rutaSolucion = Path.GetFullPath(Path.Combine(rutaActual, @".."));
        var rutaPlugins = Path.Combine(rutaSolucion, "Plugins");
        EstrategiaPuntuacionFactory.ConfigurarRutaPlugins(rutaPlugins);
    }
}
