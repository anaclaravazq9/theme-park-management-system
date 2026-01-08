using Utilidades;

namespace Tests.UtilidadesTests;

[TestClass]
public class UtilidadEncriptacionTests
{
    private const string _contrasena = "contra123$";

    [TestMethod]
    public void Encriptar_EncriptaContrasena()
    {
        var encriptada = BCrypt.Net.BCrypt.HashPassword(_contrasena);
        Assert.AreNotEqual(_contrasena, encriptada);
    }

    [TestMethod]
    public void Autenticar_RetornaTrueConContrasenaValida()
    {
        var encriptada = BCrypt.Net.BCrypt.HashPassword(_contrasena);
        Assert.IsTrue(UtilidadEncriptacion.Autenticar(_contrasena, encriptada));
    }

    [TestMethod]
    public void Autenticar_RetornaFalseConContrasenaNoValida()
    {
        var encriptada = BCrypt.Net.BCrypt.HashPassword(_contrasena);
        Assert.IsFalse(UtilidadEncriptacion.Autenticar("otraa", encriptada));
    }
}
