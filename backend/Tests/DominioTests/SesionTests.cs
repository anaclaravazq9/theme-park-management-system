using Dominio;

namespace Tests.DominioTests;

[TestClass]
public class SesionTests
{
    private readonly int _usuarioId = 1;
    private Sesion? _sesion;

    [TestInitialize]
    public void Setup()
    {
        _sesion = new Sesion(_usuarioId);
    }

    [TestMethod]
    public void Constructor_InicializaSesion()
    {
        var sesion = new Sesion();
        Assert.IsNotNull(sesion);
    }

    [TestMethod]
    public void Constructor_AsignaUnUsuarioIdASesion()
    {
        Assert.AreEqual(_usuarioId, _sesion.UsuarioId);
    }

    [TestMethod]
    public void Constructor_GeneraTokenDeSesion()
    {
        Assert.IsFalse(string.IsNullOrEmpty(_sesion.Token));
    }

    [TestMethod]
    public void Constructor_GeneraTokensDistintosEnSesionesDistintas()
    {
        var sesion2 = new Sesion(2);
        Assert.AreNotEqual(_sesion.Token, sesion2.Token);
    }

    [TestMethod]
    public void Constructor_GeneraTokenConFormatoGuid()
    {
        Assert.IsTrue(Guid.TryParse(_sesion.Token, out _));
    }

    [TestMethod]
    public void Sesion_TieneIdAsignable()
    {
        _sesion.Id = 3;
        Assert.AreEqual(3, _sesion.Id);
    }

    [TestMethod]
    public void Sesion_TieneIndicadorDeActividad()
    {
        Assert.IsTrue(_sesion.Activa);
    }

    [TestMethod]
    public void Sesion_SePuedeHacerActiva()
    {
        _sesion.Activa = false;
        Assert.IsFalse(_sesion.Activa);
    }
}
