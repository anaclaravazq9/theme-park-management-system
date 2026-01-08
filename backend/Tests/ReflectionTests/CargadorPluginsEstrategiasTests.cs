using System.Runtime.Loader;
using Excepciones;
using IPlugins;
using Microsoft.CodeAnalysis;
using Reflection;

namespace Tests.ReflectionTests;

[TestClass]
public class CargadorPluginsEstrategiasTests
{
    private string _directorioTemporal = string.Empty; // carpeta para dlls de tests sin modificar proyecto

    [TestInitialize]
    public void Setup()
    {
        _directorioTemporal = Path.Combine(Path.GetTempPath(), "plugins_test_" + Guid.NewGuid());
        Directory.CreateDirectory(_directorioTemporal);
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
    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    public void CargarPluginsEstrategias_CarpetaNoExiste_LanzaExcepcion()
    {
        var rutaInexistente = Path.Combine(_directorioTemporal, "no_existe");
        CargadorPluginsEstrategias.CargarPluginsEstrategias(rutaInexistente);
    }

    [TestMethod]
    public void CargarPluginsEstrategias_SinDlls_DevuelveListaVacia()
    {
        var estrategias = CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
        Assert.AreEqual(0, estrategias.Count);
    }

    [TestMethod]
    public void CargarPluginsEstrategias_ConDllValida_CargaUnaEstrategia()
    {
        CompilarDllDeEstrategiaValida("EstrategiaValida", _directorioTemporal);
        var estrategias = CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
        Assert.AreEqual(1, estrategias.Count);
        Assert.AreEqual("EstrategiaValida", estrategias[0].Tipo);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CargarPluginsEstrategias_DllSinClaseValida_LanzaExcepcion()
    {
        CompilarDllSinClaseValida("DllInvalida", _directorioTemporal);
        CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CargarPluginsEstrategias_DllNoEsClase_LanzaExcepcion()
    {
        CompilarDllSinClaseValida("EstrategiaInvalida", _directorioTemporal);
        CompilarDllNoClase("DllNoClase", _directorioTemporal);
        CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CargarPluginsEstrategias_DllClaseSinTipo_LanzaExcepcion()
    {
        CompilarDllClaseSinTipo("DllSinTipo", _directorioTemporal);
        CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CargarPluginsEstrategias_DllSinMetodoCalcularPuntos_LanzaExcepcion()
    {
        CompilarDllSinMetodoCalcular("EstrategiaSinMetodo", _directorioTemporal);
        CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
    }

    [TestMethod]
    public void CargarPluginsEstrategias_DllVariasClases_CargaClase()
    {
        CompilarDllVariasClases("VariosDlls", _directorioTemporal);
        CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CargarPluginsEstrategias_DllClaseAbstracta_NoCargaEstrategia()
    {
        CompilarDllAbstracta("EstrategiaAbstracta", _directorioTemporal);
        CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    public void CargarPluginsEstrategias_DllConPropiedadTipoSoloSetter_LanzaExcepcion()
    {
        CompilarDllClaseConTipoSoloSet("EstrategiaSoloSet", _directorioTemporal);
        CargadorPluginsEstrategias.CargarPluginsEstrategias(_directorioTemporal);
    }

    private static void CompilarDllDeEstrategiaValida(string nombre, string destino)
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

        CompilarCodigoADll(nombre, destino, codigo);
    }

    private static void CompilarDllNoClase(string nombre, string destino)
    {
        var codigo = $@"
            using IPlugins;
            namespace Plugins
            {{
                public struct {nombre}
                {{
                    public string Tipo => ""{nombre}"";
                    public int CalcularPuntos(string a, string b) => 999;
                }}
            }}
        ";

        CompilarCodigoADll(nombre, destino, codigo);
    }

    private void CompilarDllSinClaseValida(string nombre, string destino)
    {
        var codigo = @"
                public class ClaseVacia
                {
                    public void Nada() {}
                }
            ";
        CompilarCodigoADll(nombre, destino, codigo);
    }

    private void CompilarDllClaseSinTipo(string nombre, string destino)
    {
        var codigo = $@"
            using IPlugins;
            namespace Plugins
            {{
                public class {nombre} : IEstrategiaPuntuacion
                {{
                    public int CalcularPuntos(string a, string b) => 42;
                }}
            }}";

        CompilarCodigoADll(nombre, destino, codigo);
    }

    private void CompilarDllSinMetodoCalcular(string nombre, string destino)
    {
        var codigo = $@"
        using IPlugins;
        namespace Plugins
        {{
            public class {nombre} : IEstrategiaPuntuacion
            {{
                public string Tipo {{ get; }} => ""{nombre}"";
            }}
        }}";
        CompilarCodigoADll(nombre, destino, codigo);
    }

    private void CompilarDllVariasClases(string nombre, string destino)
    {
        var codigo = $@"
        using IPlugins;

        namespace Plugins
        {{
            public interface IInterfazPlugin
            {{
            void MetodoDummy();
            }}

            public class {nombre} : IEstrategiaPuntuacion
            {{
                public string Tipo => null; 
                public int CalcularPuntos(string a, string b) => 42;
            }}
        }}";

        CompilarCodigoADll(nombre, destino, codigo);
    }

    private void CompilarDllAbstracta(string nombre, string destino)
    {
        var codigo = $@"
        using IPlugins;
        namespace Plugins
        {{
            public abstract class {nombre} : IEstrategiaPuntuacion
            {{
                public string Tipo => ""{nombre}"";
                public int CalcularPuntos(string a, string b) => 10;
            }}
        }}";
        CompilarCodigoADll(nombre, destino, codigo);
    }

    private void CompilarDllClaseConTipoSoloSet(string nombre, string destino)
    {
        var codigo = $@"
        using IPlugins;
        namespace Plugins
        {{
            public class {nombre} : IEstrategiaPuntuacion
            {{
                public string Tipo {{ set {{ }} }}  // Solo setter, sin getter
                public int CalcularPuntos(string a, string b) => 123;
            }}
        }}";

        CompilarCodigoADll(nombre, destino, codigo);
    }

    private static void
        CompilarCodigoADll(string nombre, string destino, string codigo) // generar dll a partir de string
    {
        var tree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree
            .ParseText(codigo); // convertir código a árbol de sintaxis que el compilador entiende

        var refs = AssemblyLoadContext.Default.Assemblies
            .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location) && File.Exists(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .ToList(); // Referencias a todos los assemblies cargados en el proyecto, necesarios para resolver tipos usados.
        refs.Add(MetadataReference.CreateFromFile(typeof(IEstrategiaPuntuacion).Assembly.Location));
        refs.Add(MetadataReference.CreateFromFile(typeof(Enumerable).Assembly.Location));

        var compilacion =
            Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(// Crear la compilación dinámica para generar un DLL
                nombre,
                [tree],
                refs,
                new Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var path = Path.Combine(destino,
            $"{nombre}.dll"); // construir la ruta completa donde se guardará el archivo DLL generado.

        compilacion.Emit(path); // ejecutar la compilación y guardar el resultado en disco.
    }
}
