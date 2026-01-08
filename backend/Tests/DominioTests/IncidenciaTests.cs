using Dominio;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class IncidenciaTests
{
    private DateTime _fechaValida;
    private string _nombreValido = null!;
    private string _descripcionValida = null!;
    private Incidencia _incidencia = null!;
    private Incidencia _otraIncidencia = null!;
    private DateTime _fechaFinValida;

    [TestInitialize]
    public void Setup()
    {
        _fechaValida = new DateTime(2000, 1, 1);
        _nombreValido = "Corte de luz";
        _descripcionValida = "No hay energía en el sector A";
        _incidencia = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, null);
        _fechaFinValida = new DateTime(2000, 1, 2);
        var otroNombreValido = "Oxidación de rieles";
        var otraDescripcionValida = "Los rieles de la montaña rusa están oxidados";
        var otraFechaValida = new DateTime(2023, 1, 1);
        _otraIncidencia = new Incidencia(otroNombreValido, otraDescripcionValida, otraFechaValida, null);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaNombre()
    {
        Assert.AreEqual(_nombreValido, _incidencia.Nombre);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaDescripción()
    {
        Assert.AreEqual(_descripcionValida, _incidencia.Descripcion);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaFecha()
    {
        Assert.AreEqual(_fechaValida, _incidencia.Fecha);
    }

    [TestMethod]
    public void AsignarId_AsignaValorCorrectamente()
    {
        _incidencia.Id = 1;
        Assert.AreEqual(1, _incidencia.Id);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    [DataRow("nombre")]
    [DataRow("descripcion")]
    public void Constructor_ValidaCampos_NoVacios(string campo)
    {
        var nombre = _nombreValido;
        var descripcion = _descripcionValida;

        if(campo == "nombre")
        {
            nombre = string.Empty;
        }
        else if(campo == "descripcion")
        {
            descripcion = string.Empty;
        }

        _ = new Incidencia(nombre, descripcion, _fechaValida, null);
    }

    [TestMethod]
    public void Constructor_InicializaFechaFin_SiTiene()
    {
        _ = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, _fechaFinValida);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFecha_NoPuedeSerLaPorDefecto()
    {
        _ = new Incidencia(_nombreValido, _descripcionValida, default, null);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFechaFin_NoPuedeSerMenorAFechaInicio()
    {
        var fechaFin = _fechaValida.AddDays(-1);
        _ = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, fechaFin);
    }

    [TestMethod]
    public void Constructor_ValidaFechaFin_MuchoMayorAFechaInicio_NoLanzaExcepcion()
    {
        var fechaFin = _fechaValida.AddDays(2);
        _ = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, fechaFin);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ValidaFechaFin_NoPuedeSerIgualAFechaInicio()
    {
        _ = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, _fechaValida);
    }

    [TestMethod]
    public void Constructor_ValidaFechaFin_MayorAFechaInicio_NoLanzaExcepcion()
    {
        var fechaFin = _fechaValida.AddDays(1);
        _ = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, fechaFin);
    }

    [TestMethod]
    public void Constructor_ValidaFechaFin_Null_NoLanzaExcepcion()
    {
        _ = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, null);
    }

    [TestMethod]
    public void EsTemporal_RetornaFalse_FechaFinNull()
    {
        var incidencia = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, null);

        Assert.IsFalse(incidencia.EsTemporal());
    }

    [TestMethod]
    public void EsTemporal_RetornaTrue_FechaFinTieneValor()
    {
        var incidencia = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, _fechaFinValida);

        Assert.IsTrue(incidencia.EsTemporal());
    }

    [TestMethod]
    public void TemporalEstaActivaEnRango_Temporal_Superpone_RetornaTrue()
    {
        var fechaInicioIncidencia = new DateTime(2000, 1, 1);
        var fechaFinIncidencia = new DateTime(2000, 1, 3);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, fechaInicioIncidencia, fechaFinIncidencia);
        var inicio = new DateTime(2000, 1, 2);
        var fin = new DateTime(2000, 1, 4);

        Assert.IsTrue(incidenciaTemporal.TemporalEstaActivaEnRango(inicio, fin));
    }

    [TestMethod]
    public void TemporalEstaActivaEnRango_Temporal_FinalIgualAInicioRango_RetornaFalse()
    {
        var fechaInicioIncidencia = new DateTime(2000, 1, 1);
        var fechaFinIncidencia = new DateTime(2000, 1, 2);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, fechaInicioIncidencia, fechaFinIncidencia);
        var inicio = new DateTime(2000, 1, 2);
        var fin = new DateTime(2000, 1, 3);

        Assert.IsFalse(incidenciaTemporal.TemporalEstaActivaEnRango(inicio, fin));
    }

    [TestMethod]
    public void TemporalEstaActivaEnRango_Temporal_FechaIgualAFinRango_RetornaFalse()
    {
        var fechaInicioIncidencia = new DateTime(2000, 1, 3);
        var fechaFinIncidencia = new DateTime(2000, 1, 4);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, fechaInicioIncidencia, fechaFinIncidencia);
        var inicio = new DateTime(2000, 1, 1);
        var fin = new DateTime(2000, 1, 3); // equal to Fecha (start)

        Assert.IsFalse(incidenciaTemporal.TemporalEstaActivaEnRango(inicio, fin));
    }

    [TestMethod]
    public void TemporalEstaActivaEnRango_NoTemporal_RetornaFalse()
    {
        var inicio = _fechaValida;
        var fin = _fechaValida.AddDays(1);

        Assert.IsFalse(_incidencia.TemporalEstaActivaEnRango(inicio, fin));
    }

    [TestMethod]
    public void EstaActivaEn_NoTemporal_RetornaTrue()
    {
        var fecha = _fechaValida.AddDays(5);
        Assert.IsTrue(_incidencia.EstaActivaEn(fecha));
    }

    [TestMethod]
    public void EstaActivaEn_Temporal_EnMedio_RetornaTrue()
    {
        var inicioIncidencia = new DateTime(2000, 1, 1);
        var finIncidencia = new DateTime(2000, 1, 3);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, inicioIncidencia, finIncidencia);
        var fecha = new DateTime(2000, 1, 2);

        Assert.IsTrue(incidenciaTemporal.EstaActivaEn(fecha));
    }

    [TestMethod]
    public void EstaActivaEn_Temporal_IgualInicio_RetornaTrue()
    {
        var inicioIncidencia = new DateTime(2000, 1, 1);
        var finIncidencia = new DateTime(2000, 1, 3);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, inicioIncidencia, finIncidencia);
        var fecha = inicioIncidencia;

        Assert.IsTrue(incidenciaTemporal.EstaActivaEn(fecha));
    }

    [TestMethod]
    public void EstaActivaEn_Temporal_IgualFin_RetornaTrue()
    {
        var inicioIncidencia = new DateTime(2000, 1, 1);
        var finIncidencia = new DateTime(2000, 1, 3);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, inicioIncidencia, finIncidencia);
        var fecha = finIncidencia;

        Assert.IsTrue(incidenciaTemporal.EstaActivaEn(fecha));
    }

    [TestMethod]
    public void EstaActivaEn_Temporal_AntesInicio_RetornaFalse()
    {
        var inicioIncidencia = new DateTime(2000, 1, 2);
        var finIncidencia = new DateTime(2000, 1, 4);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, inicioIncidencia, finIncidencia);
        var fecha = inicioIncidencia.AddDays(-1);

        Assert.IsFalse(incidenciaTemporal.EstaActivaEn(fecha));
    }

    [TestMethod]
    public void EstaActivaEn_Temporal_DespuesFin_RetornaFalse()
    {
        var inicioIncidencia = new DateTime(2000, 1, 1);
        var finIncidencia = new DateTime(2000, 1, 3);
        var incidenciaTemporal = new Incidencia(_nombreValido, _descripcionValida, inicioIncidencia, finIncidencia);
        var fecha = finIncidencia.AddDays(1);

        Assert.IsFalse(incidenciaTemporal.EstaActivaEn(fecha));
    }

    [TestMethod]
    public void Equals_RetornaTrueSiLosIdsSonIguales()
    {
        _incidencia.Id = 1;
        _otraIncidencia.Id = 1;
        var sonIguales = _incidencia.Equals(_otraIncidencia);
        Assert.IsTrue(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiLosIdsSonDiferentes()
    {
        _incidencia.Id = 1;
        _otraIncidencia.Id = 2;
        var sonIguales = _incidencia.Equals(_otraIncidencia);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiElOtroObjetoEsNulo()
    {
        var sonIguales = _incidencia.Equals(null);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiUnObjetoNoEsIncidencia()
    {
        var otro = 0;
        var sonIguales = _incidencia.Equals(otro);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoTrue()
    {
        _incidencia.Id = 1;
        var otraIncidencia = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, null);
        otraIncidencia.Id = 1;
        Assert.AreEqual(_incidencia.GetHashCode(), otraIncidencia.GetHashCode());
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoFalse()
    {
        _incidencia.Id = 1;
        var otraIncidencia = new Incidencia(_nombreValido, _descripcionValida, _fechaValida, null);
        otraIncidencia.Id = 2;
        Assert.AreNotEqual(_incidencia.GetHashCode(), otraIncidencia.GetHashCode());
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaIncidencia()
    {
        var incidencia = new Incidencia();
        Assert.IsNotNull(incidencia);
    }
}
