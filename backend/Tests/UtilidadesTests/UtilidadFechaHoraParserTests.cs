using Excepciones;
using Utilidades;
namespace Tests.UtilidadesTests;

[TestClass]
public class UtilidadFechaHoraParserTests
{
    [TestMethod]
    public void Parse_ConvierteStringAFechaCorrectamente()
    {
        var fecha = UtilidadFechaHoraParser.ConvertirStringAFecha("2025-04-22T14:30");
        Assert.AreEqual(new DateTime(2025, 4, 22, 14, 30, 0), fecha);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Parse_LanzaExcepcionSiFormatoInvalido()
    {
        UtilidadFechaHoraParser.ConvertirStringAFecha("02/09/2025 14:45");
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Parse_LanzaExcepcionSiEsEspacioEnBlanco()
    {
        UtilidadFechaHoraParser.ConvertirStringAFecha(" ");
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Parse_LanzaExcepcionSiEsNull()
    {
        UtilidadFechaHoraParser.ConvertirStringAFecha(null);
    }

    [TestMethod]
    public void ToString_ConvierteFechaAStringISOCorrectamente()
    {
        var fecha = new DateTime(2025, 9, 2, 14, 45, 0);
        var texto = UtilidadFechaHoraParser.ConvertirFechaAString(fecha);

        Assert.AreEqual("2025-09-02T14:45", texto);
    }
}
