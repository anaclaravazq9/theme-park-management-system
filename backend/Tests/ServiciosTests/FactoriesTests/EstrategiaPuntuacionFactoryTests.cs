using System.Runtime.Loader;
using Dominio.Puntuaciones;
using Excepciones;
using Microsoft.CodeAnalysis;
using Servicios.Factories;

namespace Tests.ServiciosTests.FactoriesTests;

[TestClass]
public class EstrategiaPuntuacionFactoryTests
{
    private string _directorioTemporal = string.Empty; // carpeta para dlls de tests sin modificar proyecto

    [TestInitialize]
    public void Setup()
    {
        _directorioTemporal = Path.Combine(Path.GetTempPath(), "plugins_test_" + Guid.NewGuid());
        Directory.CreateDirectory(_directorioTemporal);
        EstrategiaPuntuacionFactory.ConfigurarRutaPlugins(_directorioTemporal);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if(Directory.Exists(_directorioTemporal))
        {
            foreach(var file in Directory.GetFiles(_directorioTemporal))
            {
                try
                {
                    File.Delete(file); // Intentar borrar archivos antiguos, ignorar si están en uso.
                }
                catch
                {
                }
            }
        }
    }

    [TestMethod]
    public void CrearEstrategiaPuntuacion_ConAtraccion_RetornaEstrategiaCorrectamente()
    {
        var nombreEstrategia = "Atracción";

        var estrategia = EstrategiaPuntuacionFactory.CrearEstrategiaPuntuacion(nombreEstrategia);

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionPorAtraccion));
        Assert.AreEqual("Atracción", estrategia.Tipo);
    }

    [TestMethod]
    public void CrearEstrategiaPuntuacion_ConCombo_RetornaEstrategiaCorrectamente()
    {
        var nombreEstrategia = "Combo";

        var estrategia = EstrategiaPuntuacionFactory.CrearEstrategiaPuntuacion(nombreEstrategia);

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionCombo));
        Assert.AreEqual("Combo", estrategia.Tipo);
    }

    [TestMethod]
    public void CrearEstrategiaPuntuacion_ConEvento_RetornaEstrategiaCorrectamente()
    {
        var nombreEstrategia = "Evento";

        var estrategia = EstrategiaPuntuacionFactory.CrearEstrategiaPuntuacion(nombreEstrategia);

        Assert.IsNotNull(estrategia);
        Assert.IsInstanceOfType(estrategia, typeof(PuntuacionPorEvento));
        Assert.AreEqual("Evento", estrategia.Tipo);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void CrearEstrategiaPuntuacion_ConOtroNoValido_LanzaExcepcion()
    {
        var nombreEstrategia = "Otro";

        EstrategiaPuntuacionFactory.CrearEstrategiaPuntuacion(nombreEstrategia);
    }

    [TestMethod]
    public void ListarEstrategiasDisponibles_RetornaNombresDeTodasLasEstrategias()
    {
        var estrategias = EstrategiaPuntuacionFactory.ListarEstrategiasDisponibles();

        Assert.AreEqual(3, estrategias.Count);
        CollectionAssert.Contains(estrategias, "Atracción");
        CollectionAssert.Contains(estrategias, "Combo");
        CollectionAssert.Contains(estrategias, "Evento");
    }

    [TestMethod]
    public void RecuperarInstanciaDeEstrategia_RetornaEstrategiaCorrectamente()
    {
        var nombreEstrategia = "Combo";

        var estrategia = EstrategiaPuntuacionFactory.RecuperarInstanciaDeEstrategia(nombreEstrategia);

        Assert.AreEqual("Combo", estrategia.Tipo);
    }

    [TestMethod]
    public void RecuperarInstanciaDeEstrategia_RetornaAtraccion_SiSeIngresaNombreInvalido()
    {
        var estrategia = EstrategiaPuntuacionFactory.RecuperarInstanciaDeEstrategia("Otro nombre");

        Assert.AreEqual("Atracción", estrategia.Tipo);
    }

    [TestMethod]
    public void ConfigurarRutaPlugins_AgregaNuevaEstrategiaExternamente()
    {
        CompilarDllEnRuta("EstrategiaTest", _directorioTemporal);
        EstrategiaPuntuacionFactory.ConfigurarRutaPlugins(_directorioTemporal);
        var estrategiaCreada = EstrategiaPuntuacionFactory.CrearEstrategiaPuntuacion("EstrategiaTest");
        Assert.AreEqual("EstrategiaTest", estrategiaCreada.Tipo);
    }

    [TestMethod]
    public void CrearEstrategiaPuntuacion_CargaPluginsAntesDeCrear()
    {
        CompilarDllEnRuta("EstrategiaTest2", _directorioTemporal);
        var estrategia = EstrategiaPuntuacionFactory.CrearEstrategiaPuntuacion("EstrategiaTest2");
        Assert.IsNotNull(estrategia);
        Assert.AreEqual("EstrategiaTest2", estrategia.Tipo);
    }

    [TestMethod]
    public void ListarEstrategiasDisponibles_CargaPluginsAntesDeListar()
    {
        CompilarDllEnRuta("EstrategiaTest3", _directorioTemporal);
        var estrategias = EstrategiaPuntuacionFactory.ListarEstrategiasDisponibles();
        CollectionAssert.Contains(estrategias, "EstrategiaTest3");
    }

    private void CompilarDllEnRuta(string nombre, string ruta)
    {
        var codigo = $@"
        using System.Collections.Generic;
        using Dominio;
        using IPlugins;

        namespace Plugins
        {{
            public class {nombre} : IEstrategiaPuntuacion
            {{
                public string Tipo {{ get; }} = ""{nombre}"";
    
                public int CalcularPuntos(string jsonVisitaCalculo, string jsonVisitasPrevias)
                {{
                    return 100;
                }}
            }}
        }}
        ";

        var tree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree
            .ParseText(codigo); // convertir código a árbol de sintaxis que el compilador entiende

        var refs = AssemblyLoadContext.Default.Assemblies
            .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location) && File.Exists(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .ToList(); // Referencias a todos los assemblies cargados en el proyecto, necesarios para resolver tipos usados.

        var compilacion =
            Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(// Crear la compilación dinámica para generar un DLL
                nombre,
                [tree],
                refs,
                new Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var path = Path.Combine(ruta,
            $"{nombre}.dll"); // construir la ruta completa donde se guardará el archivo DLL generado.

        compilacion.Emit(path); // ejecutar la compilación y guardar el resultado en disco.
    }
}
