using Dominio;
using Dominio.Enums;
using IServicios.IGestores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controladores;
using WebAPI.DTOs.Request;
using WebAPI.DTOs.Response;

namespace Tests.WebAPITests.ControladoresTests;

[TestClass]
public class ControladorCanjesTests
{
    private ControladorCanjes? _controlador;
    private Usuario? _visitante;
    private Recompensa? _recompensa;
    private Canje? _canje;
    private List<Canje>? _canjes;

    [TestInitialize]
    public void Setup()
    {
        _visitante = new Usuario(
            "Ana",
            "Martínez",
            "ana@correo.com",
            "pass123",
            [TipoRol.Visitante],
            new DateTime(2000, 5, 10),
            NivelMembresia.Premium);

        _recompensa = new Recompensa(
            "Gorra oficial",
            "Gorra negra con logo",
            100,
            5,
            NivelMembresia.Estandar)
        { Id = 1 };

        _canje = new Canje(DateTime.Now, _visitante!, _recompensa) { Id = 7 };

        _canjes =
        [
            new Canje(new DateTime(2025, 10, 27)!, _visitante!, _recompensa!) { Id = 1 },
            new Canje(new DateTime(2025, 10, 28), _visitante!, _recompensa!) { Id = 2 }
        ];
    }

    [TestMethod]
    public void CrearCanje_VisitanteYRecompensaValidos_DevuelveCanjeCreado()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.RealizarCanje(It.IsAny<int>(), It.IsAny<Usuario>()))
              .Returns(_canje!);

        _controlador = CrearControladorConGestor(gestor, _visitante!);

        var request = CrearCanjeRequest();
        var idRequest = request.IdRecompensa;

        var resultado = _controlador.CrearCanje(request).Result as CreatedResult;
        var respuesta = resultado!.Value as CrearCanjeResponse;

        gestor.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(_canje!.Id, respuesta!.Id);
        Assert.AreEqual(_canje!.Recompensa, respuesta.Recompensa);
        Assert.AreEqual(_canje!.Visitante, respuesta.Visitante);
        Assert.AreEqual(_canje!.FechaCanje, respuesta.Fecha);
    }

    [TestMethod]
    public void ObtenerCanjes_VisitanteValido_DevuelveListaDeCanjes()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.ObtenerCanjesDeUsuario(It.IsAny<Usuario>()))
            .Returns(_canjes!);

        _controlador = CrearControladorConGestor(gestor, _visitante!);

        var resultado = _controlador.ObtenerCanjes().Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerCanjesResponse;

        gestor.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(2, respuesta!.Canjes.Count);
        Assert.AreEqual(1, respuesta!.Canjes[0].Id);
        Assert.AreEqual(2, respuesta!.Canjes[1].Id);
        Assert.AreEqual(_canje!.Recompensa.Id, respuesta.Canjes[0].RecompensaId);
        Assert.AreEqual(_canje!.Recompensa.Id, respuesta.Canjes[1].RecompensaId);
        Assert.AreEqual(new DateTime(2025, 10, 27), respuesta.Canjes[0].FechaCanje);
        Assert.AreEqual(new DateTime(2025, 10, 28), respuesta.Canjes[1].FechaCanje);
        Assert.AreEqual("Gorra oficial", respuesta.Canjes[0].RecompensaNombre);
        Assert.AreEqual("Gorra oficial", respuesta.Canjes[1].RecompensaNombre);
        Assert.AreEqual("Gorra negra con logo", respuesta.Canjes[0].RecompensaDescripcion);
        Assert.AreEqual("Gorra negra con logo", respuesta.Canjes[1].RecompensaDescripcion);
        Assert.AreEqual(100, respuesta.Canjes[0].CostoPuntos);
        Assert.AreEqual(100, respuesta.Canjes[1].CostoPuntos);
        Assert.AreEqual(5, respuesta.Canjes[0].CantidadDisponible);
        Assert.AreEqual(5, respuesta.Canjes[1].CantidadDisponible);
        Assert.AreEqual(NivelMembresia.Estandar.ToString(), respuesta.Canjes[0].NivelMembresiaRequerido);
        Assert.AreEqual(NivelMembresia.Estandar.ToString(), respuesta.Canjes[1].NivelMembresiaRequerido);
        Assert.AreEqual(_visitante!.Id, respuesta.Canjes[0].VisitanteId);
        Assert.AreEqual(_visitante!.Id, respuesta.Canjes[1].VisitanteId);
    }

    [TestMethod]
    public void ObtenerCanjes_VisitanteSinCanjes_DevuelveListaVacia()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.ObtenerCanjesDeUsuario(It.IsAny<Usuario>()))
            .Returns([]);

        _controlador = CrearControladorConGestor(gestor, _visitante!);

        var resultado = _controlador.ObtenerCanjes().Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerCanjesResponse;

        gestor.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(0, respuesta!.Canjes.Count);
    }

    [TestMethod]
    public void ObtenerCanjes_VerificaQueUsaUsuarioDelContexto()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.ObtenerCanjesDeUsuario(It.Is<Usuario>(u => u.Id == _visitante!.Id)))
            .Returns(_canjes!);

        _controlador = CrearControladorConGestor(gestor, _visitante!);

        var resultado = _controlador.ObtenerCanjes().Result as OkObjectResult;

        gestor.VerifyAll();
        Assert.IsNotNull(resultado);
    }

    // HELPERS

    private ControladorCanjes CrearControladorConGestor(Mock<IGestorRecompensas> gestor, Usuario usuario)
    {
        var controlador = new ControladorCanjes(gestor.Object);
        controlador.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controlador.ControllerContext.HttpContext.Items["usuario"] = usuario;
        return controlador;
    }

    private CrearCanjeRequest CrearCanjeRequest()
    {
        return new CrearCanjeRequest()
        {
            IdRecompensa = _recompensa!.Id
        };
    }
}
