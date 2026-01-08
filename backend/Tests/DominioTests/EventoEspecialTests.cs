using Dominio;
using Dominio.Enums;
using Excepciones;

namespace Tests.DominioTests;

[TestClass]
public class EventoEspecialTests
{
    private string _nombreValido = null!;
    private DateTime _fechaYHoraInicioValida;
    private int _aforoValido;
    private int _costoAdicionalValido;
    private List<Atraccion> _atraccionesIncluidasValidas = null!;
    private EventoEspecial _eventoEspecial = null!;

    [TestInitialize]
    public void Setup()
    {
        _nombreValido = "Noche de churros";
        _fechaYHoraInicioValida = DateTime.Today.AddDays(1);
        _aforoValido = 1;
        _costoAdicionalValido = 10;
        _atraccionesIncluidasValidas = [];
        _eventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
    }

    [TestMethod]
    public void Constructor_AsignaNombreCorrectamente()
    {
        Assert.AreEqual(_nombreValido, _eventoEspecial.Nombre);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ValidaNombreNoNuloNiVacio()
    {
        _nombreValido = string.Empty;
        _eventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
    }

    [TestMethod]
    public void Constructor_AsignaFechaYHoraIncioCorrectamente()
    {
        Assert.AreEqual(_fechaYHoraInicioValida, _eventoEspecial.FechaYHoraInicio);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ValidaFechaYHoraInicioNoDefault()
    {
        _fechaYHoraInicioValida = default;
        _eventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
    }

    [TestMethod]
    public void Constructor_InicializaFechaYHoraFinCorrectamente()
    {
        var fechaYHoraFinEsperada = _fechaYHoraInicioValida.AddHours(EventoEspecial._duracionPorDefecto);
        Assert.AreEqual(fechaYHoraFinEsperada, _eventoEspecial.FechaYHoraFin);
    }

    [TestMethod]
    public void Constructor_AsignaAforoCorrectamente()
    {
        Assert.AreEqual(_aforoValido, _eventoEspecial.Aforo);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ValidaAforoDistintoQueCero()
    {
        _aforoValido = 0;
        _eventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ValidaAforoNoSeaMenorQueCero()
    {
        _aforoValido = -1;
        _eventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
    }

    [TestMethod]
    public void Constructor_InicializaCuposDisponiblesIgualAforo()
    {
        Assert.AreEqual(_eventoEspecial.Aforo, _eventoEspecial.CuposDisponibles);
    }

    [TestMethod]
    public void OcuparCupo_RestaUnoACuposDisponibles()
    {
        _eventoEspecial.OcuparCupo();
        Assert.AreEqual(_eventoEspecial.Aforo - 1, _eventoEspecial.CuposDisponibles);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void OcuparCupo_NoPermiteCuposDisponiblesNegativos()
    {
        _eventoEspecial.OcuparCupo();
        _eventoEspecial.OcuparCupo();
    }

    [TestMethod]
    public void Constructor_InicializaCostoAdicionalCorrectamente()
    {
        Assert.AreEqual(_costoAdicionalValido, _eventoEspecial.CostoAdicional);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ValidaCostoAdicionalNoSeaMenorQueCero()
    {
        _costoAdicionalValido = -1;
        _eventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
    }

    [TestMethod]
    public void Constructor_InicializaListaDeAtraccionesIncluidasCorrectamente()
    {
        CollectionAssert.AreEqual(_atraccionesIncluidasValidas, _eventoEspecial.AtraccionesIncluidas.ToList());
    }

    [TestMethod]
    public void EstaEnCursoEn_RetornaTrueSiLaFechaEstaDentroDelRango()
    {
        var fechaEnRango = _fechaYHoraInicioValida.AddHours(1);
        var enCurso = _eventoEspecial.EstaEnCursoEn(fechaEnRango);
        Assert.IsTrue(enCurso);
    }

    [TestMethod]
    public void EstaEnCursoEn_RetornaFalseSiLaFechaEsAntesDelRango()
    {
        var fechaAntesDelRango = _fechaYHoraInicioValida.AddHours(-1);
        var enCurso = _eventoEspecial.EstaEnCursoEn(fechaAntesDelRango);
        Assert.IsFalse(enCurso);
    }

    [TestMethod]
    public void EstaEnCursoEn_RetornaFalseSiLaFechaEsDespuesDelRango()
    {
        var fechaDespuesDelRango = _fechaYHoraInicioValida.AddHours(EventoEspecial._duracionPorDefecto + 1);
        var enCurso = _eventoEspecial.EstaEnCursoEn(fechaDespuesDelRango);
        Assert.IsFalse(enCurso);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void AgregarAtraccionesIncluidas_ValidaAtraccionesNoNull()
    {
        _eventoEspecial.AgregarAtraccionesIncluidas(null);
    }

    [TestMethod]
    public void AgregarAtraccionesIncluidas_AgregaCorrectamenteLasAtracciones()
    {
        var nuevaAtraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 10, 10, "Descripcion");
        _atraccionesIncluidasValidas.Add(nuevaAtraccion);
        _eventoEspecial.AgregarAtraccionesIncluidas(_atraccionesIncluidasValidas);

        CollectionAssert.AreEquivalent(_atraccionesIncluidasValidas, _eventoEspecial.AtraccionesIncluidas.ToList());
    }

    [TestMethod]
    public void Equals_RetornaTrueSiLosIdsSonIguales()
    {
        _eventoEspecial.Id = 1;
        var sonIguales = _eventoEspecial.Equals(_eventoEspecial);
        Assert.IsTrue(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiLosIdsSonDiferentes()
    {
        _eventoEspecial.Id = 1;
        var otroEventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
        otroEventoEspecial.Id = 2;
        var sonIguales = _eventoEspecial.Equals(otroEventoEspecial);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiElOtroObjetoEsNulo()
    {
        var sonIguales = _eventoEspecial.Equals(null);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void Equals_RetornaFalseSiUnObjetoNoEsEventoEspecial()
    {
        var otro = 0;
        var sonIguales = _eventoEspecial.Equals(otro);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoTrue()
    {
        _eventoEspecial.Id = 1;
        var otroEventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
        otroEventoEspecial.Id = 1;
        Assert.AreEqual(_eventoEspecial.GetHashCode(), otroEventoEspecial.GetHashCode());
    }

    [TestMethod]
    public void GetHashCode_FuncionaOkCasoFalse()
    {
        _eventoEspecial.Id = 1;
        var otroEventoEspecial = new EventoEspecial(_nombreValido, _fechaYHoraInicioValida, _aforoValido, _costoAdicionalValido);
        otroEventoEspecial.Id = 2;
        Assert.AreNotEqual(_eventoEspecial.GetHashCode(), otroEventoEspecial.GetHashCode());
    }

    [TestMethod]
    public void ContieneAtraccion_RetornaTrueSiContieneLaAtraccion()
    {
        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 12, 100, "desc") { Id = 3 };
        _eventoEspecial.AtraccionesIncluidas.Add(atraccion);
        Assert.IsTrue(_eventoEspecial.ContieneAtraccion(atraccion.Id));
    }

    [TestMethod]
    public void ContieneAtraccion_RetornaFalseSiNoContieneLaAtraccion()
    {
        Assert.IsFalse(_eventoEspecial.ContieneAtraccion(100));
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaEvento()
    {
        var evento = new EventoEspecial();
        Assert.IsNotNull(evento);
    }
}
