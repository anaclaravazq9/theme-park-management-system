using Dominio;
using Dominio.Enums;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class AtraccionTests
{
    private Atraccion _atraccion = null!;
    private string _nombreValido = null!;
    private TipoDeAtraccion _tipoDeAtraccionValido;
    private int _edadMinimaValida;
    private int _capacidadMaximaValida;
    private string _descripcionValida = null!;
    private const int _limiteCapacidad = 10000;

    [TestInitialize]
    public void Setup()
    {
        _nombreValido = "Gusano loco";
        _tipoDeAtraccionValido = TipoDeAtraccion.MontanaRusa;
        _edadMinimaValida = 5;
        _capacidadMaximaValida = 100;
        _descripcionValida = "Una montaña rusa divertida con forma de gusano.";
        _atraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaNombre()
    {
        Assert.AreEqual(_nombreValido, _atraccion.Nombre);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaTipoDeAtraccion()
    {
        Assert.AreEqual(_tipoDeAtraccionValido, _atraccion.TipoDeAtraccion);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaEdadMinima()
    {
        Assert.AreEqual(_edadMinimaValida, _atraccion.EdadMinima);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaCapacidadMaxima()
    {
        Assert.AreEqual(_capacidadMaximaValida, _atraccion.CapacidadMaxima);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaDescripcion()
    {
        Assert.AreEqual(_descripcionValida, _atraccion.Descripcion);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaIncidenciasActivas()
    {
        Assert.AreEqual(0, _atraccion.IncidenciasActivas.Count);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaCapacidadLibre()
    {
        Assert.AreEqual(_atraccion.CapacidadMaxima, _atraccion.CapacidadLibre);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaNombreNoNuloNiVacio()
    {
        _nombreValido = string.Empty;
        _atraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaEdadMinimaMayorOIgualA0()
    {
        _edadMinimaValida = -1;
        _atraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaCapacidadMaximaMayorA0()
    {
        _capacidadMaximaValida = -1;
        _atraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaCapacidadNoNula()
    {
        _capacidadMaximaValida = 0;
        _atraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaCapacidadMaximaMenorOIgualALimiteCapacidad()
    {
        _capacidadMaximaValida = _limiteCapacidad + 1;
        _atraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    [DataRow(501)]
    public void Constructor_ConParametros_ValidaLargoDescripcionNoMayorALargoPermitido(int longitud)
    {
        _descripcionValida = new string('a', longitud);
        _atraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ConParametros_ValidaTipoDeAtraccion()
    {
        var tipoInvalido = (TipoDeAtraccion)999;
        new Atraccion(_nombreValido, tipoInvalido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
    }

    [TestMethod]
    public void AsignarId_AsignaValorCorrectamente()
    {
        _atraccion.Id = 1;
        Assert.AreEqual(1, _atraccion.Id);
    }

    [TestMethod]
    public void Actualizar_ActualizaNombreCorrectamente()
    {
        var nuevoNombre = "Gusano loco extremo";
        var atraccionActualizada = new Atraccion(nuevoNombre, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
        Assert.AreEqual(nuevoNombre, _atraccion.Nombre);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Actualizar_NoPermiteNombreNuloNiVacio()
    {
        var nuevoNombre = string.Empty;
        var atraccionActualizada = new Atraccion(nuevoNombre, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
    }

    [TestMethod]
    public void Actualizar_ActualizaTipoCorrectamente()
    {
        var nuevoTipo = TipoDeAtraccion.Simulador;
        var atraccionActualizada = new Atraccion(_nombreValido, nuevoTipo, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
        Assert.AreEqual(nuevoTipo, _atraccion.TipoDeAtraccion);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Actualizar_ValidaTipoDeAtraccion()
    {
        var tipoInvalido = (TipoDeAtraccion)999;
        var atraccion = new Atraccion(_nombreValido, tipoInvalido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
        _atraccion.Actualizar(atraccion);
    }

    [TestMethod]
    public void Actualizar_ActualizaEdadMinimaCorrectamente()
    {
        var nuevaEdadMinima = 10;
        var atraccionActualizada = new Atraccion(_nombreValido, _tipoDeAtraccionValido, nuevaEdadMinima, _capacidadMaximaValida, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
        Assert.AreEqual(nuevaEdadMinima, _atraccion.EdadMinima);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Actualizar_ValidaEdadMinimaMayorOIgualA0()
    {
        var nuevaEdadMinima = -1;
        var atraccionActualizada = new Atraccion(_nombreValido, _tipoDeAtraccionValido, nuevaEdadMinima, _capacidadMaximaValida, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
    }

    [TestMethod]
    public void Actualizar_ActualizaCapacidadMaximaCorrectamente()
    {
        var nuevaCapacidadMaxima = 150;
        var atraccionActualizada = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, nuevaCapacidadMaxima, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
        Assert.AreEqual(nuevaCapacidadMaxima, _atraccion.CapacidadMaxima);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Actualizar_ValidaCapacidadMaximaMayorOIgualA0()
    {
        var nuevaCapacidadMaxima = -1;
        var atraccionActualizada = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, nuevaCapacidadMaxima, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Actualizar_ValidaCapacidadMaximaMenorOIgualALimiteCapacidad()
    {
        var nuevaCapacidadMaxima = _limiteCapacidad + 1;
        var atraccionActualizada = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, nuevaCapacidadMaxima, _descripcionValida);
        _atraccion.Actualizar(atraccionActualizada);
    }

    [TestMethod]
    public void Actualizar_ActualizaDescripcionCorrectamente()
    {
        var nuevaDescripcion = "Una montaña rusa aún más peligrosa con forma de gusano.";
        var atraccionActualizada = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, nuevaDescripcion);
        _atraccion.Actualizar(atraccionActualizada);
        Assert.AreEqual(nuevaDescripcion, _atraccion.Descripcion);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [DataRow(501)]
    [TestMethod]
    public void Actualizar_ValidaLargoDescripcionNoMayorALargoPermitido(int longitud)
    {
        var nuevaDescripcion = new string('a', longitud);
        var atraccionActualizada = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, nuevaDescripcion);
        _atraccion.Actualizar(atraccionActualizada);
    }

    [TestMethod]
    public void TieneCupo_CapacidadLibreMayorA0_RetornaTrue()
    {
        var resultado = _atraccion.TieneCupo();
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void TieneCupo_CapacidadLibreEs0_RetornaFalse()
    {
        _atraccion.CapacidadLibre = 0;
        var resultado = _atraccion.TieneCupo();
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void OcuparCupo_Resta1ACapacidadLibre()
    {
        var capacidadInicial = _atraccion.CapacidadLibre;
        _atraccion.OcuparCupo();
        Assert.AreEqual(capacidadInicial - 1, _atraccion.CapacidadLibre);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void OcuparCupo_NoDejaCapacidadLibreNegativa()
    {
        _atraccion.CapacidadLibre = 0;
        _atraccion.OcuparCupo();
    }

    [TestMethod]
    public void LiberarCupo_Suma1ACapacidadLibre()
    {
        _atraccion.CapacidadLibre = 50;
        var capacidadInicial = _atraccion.CapacidadLibre;
        _atraccion.LiberarCupo();
        Assert.AreEqual(capacidadInicial + 1, _atraccion.CapacidadLibre);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void LiberarCupo_NoSuperaCapacidadMaxima()
    {
        _atraccion.CapacidadLibre = _atraccion.CapacidadMaxima;
        _atraccion.LiberarCupo();
    }

    [TestMethod]
    public void AgregarIncidenciaActiva_AgregaIncidenciaALista()
    {
        var fechaIncidencia = DateTime.Today.AddYears(-1);
        var incidencia = new Incidencia("Falla mecánica", "La atracción se detiene inesperadamente.", fechaIncidencia, null);
        _atraccion.AgregarIncidenciaActiva(incidencia);
        Assert.AreEqual(1, _atraccion.IncidenciasActivas.Count);
        Assert.AreEqual(incidencia, _atraccion.IncidenciasActivas.First());
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void AgregarIncidenciaActiva_NoPermiteIncidenciaNula()
    {
        _atraccion.AgregarIncidenciaActiva(null);
    }

    [TestMethod]
    public void EliminarIncidenciaActiva_EliminaIncidenciaDeLista()
    {
        var fechaIncidencia = DateTime.Today.AddYears(-1);
        var incidencia = new Incidencia("Falla mecánica", "La atracción se detiene inesperadamente.", fechaIncidencia, null);
        _atraccion.AgregarIncidenciaActiva(incidencia);
        _atraccion.EliminarIncidenciaActiva(incidencia);
        Assert.AreEqual(0, _atraccion.IncidenciasActivas.Count);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void EliminarIncidenciaActiva_NoPermiteIncidenciaNula()
    {
        _atraccion.EliminarIncidenciaActiva(null);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void EliminarIncidenciaActiva_NoPermiteEliminarIncidenciaInexistente()
    {
        var fechaIncidencia = DateTime.Today.AddYears(-1);
        var incidencia = new Incidencia("Falla mecánica", "La atracción se detiene inesperadamente.", fechaIncidencia,
            null);
        _atraccion.EliminarIncidenciaActiva(incidencia);
    }

    [TestMethod]
    public void Equals_RetornaTrueSiLosIdsSonIguales()
    {
        _atraccion.Id = 1;
        var sonIguales = _atraccion.Equals(_atraccion);
        Assert.IsTrue(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiLosIdsSonDiferentes()
    {
        _atraccion.Id = 1;
        var otroNombreValido = "Tren Fantasma";
        var otrotipoDeAtraccionValido = TipoDeAtraccion.MontanaRusa;
        var otraDescripcionValida = "Tren en casa embrujada con monstruos que asustan";
        var otraAtraccion = new Atraccion(otroNombreValido, otrotipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, otraDescripcionValida);
        otraAtraccion.Id = 2;
        var sonIguales = _atraccion.Equals(otraAtraccion);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiElOtroObjetoEsNulo()
    {
        var sonIguales = _atraccion.Equals(null);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiUnObjetoNoEsAtraccion()
    {
        var otro = 0;
        var sonIguales = _atraccion.Equals(otro);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoTrue()
    {
        _atraccion.Id = 1;
        var otraAtraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
        otraAtraccion.Id = 1;
        Assert.AreEqual(_atraccion.GetHashCode(), otraAtraccion.GetHashCode());
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoFalse()
    {
        _atraccion.Id = 1;
        var otraAtraccion = new Atraccion(_nombreValido, _tipoDeAtraccionValido, _edadMinimaValida, _capacidadMaximaValida, _descripcionValida);
        otraAtraccion.Id = 2;
        Assert.AreNotEqual(_atraccion.GetHashCode(), otraAtraccion.GetHashCode());
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaAtraccion()
    {
        var atraccion = new Atraccion();
        Assert.IsNotNull(atraccion);
    }
}
