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
public class ControladorRecompensasTests
{
    private ControladorRecompensas? _controlador;
    private Recompensa? _recompensaCreada;
    private List<Recompensa>? _recompensas;

    [TestInitialize]
    public void Setup()
    {
        _recompensaCreada = new Recompensa("Gorra oficial", "Gorra negra con logo", 100, 5, NivelMembresia.Estandar);
        _recompensas =
        [
            new Recompensa("Gorra oficial", "Gorra negra con logo", 100, 5, NivelMembresia.Estandar) { Id = 1 },
            new Recompensa("Sticker Pack", "Pack de stickers", 50, 10, null) { Id = 2 }
        ];
    }

    [TestMethod]
    public void CrearRecompensa_DevuelveRecompensaCreada()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.DarDeAlta(It.IsAny<Recompensa>()))
            .Returns(_recompensaCreada!);

        _controlador = CrearControladorConGestor(gestor);

        var request = CrearRecompensaRequest();
        var resultado = _controlador.CrearRecompensa(request).Result as CreatedResult;
        var respuesta = resultado!.Value as RecompensaResponse;

        gestor.VerifyAll();
        Assert.AreEqual(_recompensaCreada!.Id, respuesta!.Id);
    }

    [TestMethod]
    public void CrearRecompensa_DevuelveDatosCorrectosRecompensa()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.DarDeAlta(It.IsAny<Recompensa>()))
            .Returns(_recompensaCreada!);

        _controlador = CrearControladorConGestor(gestor);

        var request = CrearRecompensaRequest();
        var resultado = _controlador.CrearRecompensa(request).Result as CreatedResult;
        var respuesta = resultado!.Value as RecompensaResponse;

        gestor.VerifyAll();
        Assert.AreEqual(_recompensaCreada!.Nombre, respuesta!.Nombre);
        Assert.AreEqual(_recompensaCreada!.Descripcion, respuesta!.Descripcion);
        Assert.AreEqual(_recompensaCreada!.CostoPuntos, respuesta!.CostoPuntos);
        Assert.AreEqual(_recompensaCreada!.CantidadDisponible, respuesta!.CantidadDisponible);
        Assert.AreEqual(_recompensaCreada!.NivelMembresiaRequerido.ToString(), respuesta!.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void ObtenerRecompensa_DevuelveRecompensaCorrecta()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.ObtenerRecompensa(It.IsAny<int>()))
            .Returns(_recompensaCreada!);

        _controlador = CrearControladorConGestor(gestor);

        var resultado = _controlador.ObtenerRecompensa(_recompensaCreada.Id).Result as OkObjectResult;
        var respuesta = resultado!.Value as RecompensaResponse;

        gestor.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(_recompensaCreada!.Id, respuesta!.Id);
        Assert.AreEqual(_recompensaCreada!.Nombre, respuesta.Nombre);
        Assert.AreEqual(_recompensaCreada!.Descripcion, respuesta.Descripcion);
        Assert.AreEqual(_recompensaCreada!.CostoPuntos, respuesta.CostoPuntos);
        Assert.AreEqual(_recompensaCreada!.CantidadDisponible, respuesta.CantidadDisponible);
        Assert.AreEqual(_recompensaCreada!.NivelMembresiaRequerido.ToString(), respuesta.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void ObtenerRecompensas_DevuelveListaEnResponse()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.ObtenerRecompensas()).Returns(_recompensas!);

        _controlador = CrearControladorConGestor(gestor);

        var resultado = _controlador.ObtenerRecompensas().Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerRecompensasResponse;

        gestor.VerifyAll();
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(2, respuesta!.Recompensas.Count);
        Assert.AreEqual("Gorra oficial", respuesta.Recompensas[0].Nombre);
        Assert.AreEqual("Sticker Pack", respuesta.Recompensas[1].Nombre);
    }

    [TestMethod]
    public void ObtenerRecompensas_ConDisponiblesFalse_LlamaObtenerRecompensas()
    {
        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.ObtenerRecompensas()).Returns(_recompensas!);

        _controlador = CrearControladorConGestor(gestor);

        var resultado = _controlador.ObtenerRecompensas(disponibles: false).Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerRecompensasResponse;

        gestor.Verify(g => g.ObtenerRecompensas(), Times.Once);
        gestor.Verify(g => g.ObtenerRecompensasDisponibles(), Times.Never);
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(2, respuesta!.Recompensas.Count);
    }

    [TestMethod]
    public void ObtenerRecompensas_ConDisponiblesTrue_LlamaObtenerRecompensasDisponibles()
    {
        var recompensasDisponibles = new List<Recompensa>
        {
            new Recompensa("Gorra oficial", "Gorra negra con logo", 100, 5, NivelMembresia.Estandar) { Id = 1 }
        };

        var gestor = new Mock<IGestorRecompensas>(MockBehavior.Strict);
        gestor.Setup(g => g.ObtenerRecompensasDisponibles()).Returns(recompensasDisponibles);

        _controlador = CrearControladorConGestor(gestor);

        var resultado = _controlador.ObtenerRecompensas(disponibles: true).Result as OkObjectResult;
        var respuesta = resultado!.Value as ObtenerRecompensasResponse;

        gestor.Verify(g => g.ObtenerRecompensasDisponibles(), Times.Once);
        gestor.Verify(g => g.ObtenerRecompensas(), Times.Never);
        Assert.IsNotNull(respuesta);
        Assert.AreEqual(1, respuesta!.Recompensas.Count);
        Assert.AreEqual("Gorra oficial", respuesta.Recompensas[0].Nombre);
    }

    [TestMethod]
    public void RequestSinMembresia()
    {
        var sinMembresia = CrearRecompensaRequestSinMembresia();
        var entidadSinMembresia = sinMembresia.AEntidad();
        Assert.IsNull(sinMembresia.NivelMembresiaRequerido);
        Assert.IsNull(entidadSinMembresia.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void AEntidad_ConvierteNivelMembresiaCorrectamente()
    {
        var request = new CrearRecompensaRequest
        {
            Nombre = "Gorra oficial",
            Descripcion = "Gorra negra con logo",
            CostoPuntos = 100,
            CantidadDisponible = 5,
            NivelMembresiaRequerido = "Estandar"
        };

        var recompensa = request.AEntidad();

        Assert.IsNotNull(recompensa);
        Assert.AreEqual(NivelMembresia.Estandar, recompensa.NivelMembresiaRequerido);
    }

    [TestMethod]
    public void AEntidad_SinNivelMembresia_DevuelveNull()
    {
        var request = new CrearRecompensaRequest
        {
            Nombre = "Taza oficial",
            Descripcion = "Taza blanca con logo",
            CostoPuntos = 50,
            CantidadDisponible = 10,
            NivelMembresiaRequerido = null // o string.Empty
        };

        var recompensa = request.AEntidad();

        Assert.IsNull(recompensa.NivelMembresiaRequerido);
    }

    private ControladorRecompensas CrearControladorConGestor(Mock<IGestorRecompensas> gestor)
    {
        var controlador = new ControladorRecompensas(gestor.Object);
        controlador.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controlador;
    }

    private CrearRecompensaRequest CrearRecompensaRequest()
    {
        return new CrearRecompensaRequest
        {
            Nombre = "Gorra oficial",
            Descripcion = "Gorra negra con logo",
            CostoPuntos = 100,
            CantidadDisponible = 5,
            NivelMembresiaRequerido = NivelMembresia.Estandar.ToString()
        };
    }

    private CrearRecompensaRequest CrearRecompensaRequestSinMembresia()
    {
        return new CrearRecompensaRequest
        {
            Nombre = "Gorra oficial",
            Descripcion = "Gorra negra con logo",
            CostoPuntos = 100,
            CantidadDisponible = 5,
        };
    }
}
