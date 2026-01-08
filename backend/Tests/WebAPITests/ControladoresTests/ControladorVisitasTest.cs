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
public class ControladorVisitasTest
{
    private ControladorVisitas? _controladorVisitas;
    private Visita? _visita;
    private readonly DateTime _fechaValida = DateTime.Today;
    private readonly Usuario _visitanteValido =
        Usuario.CrearVisitante("Marcos", "López", "marcos@lopez.com", "1122", new DateTime(2003, 4, 5));
    private Ticket? _ticketValido;
    private readonly Atraccion _atraccionValida =
        new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 12, 100, "desc") { Id = 1 };

    [TestInitialize]
    public void Setup()
    {
        _ticketValido = new TicketGeneral(_fechaValida);
        _visitanteValido.Id = 1;
        _visitanteValido.AgregarTicket(_ticketValido);
        _visita = new Visita(_fechaValida, _visitanteValido, _atraccionValida, _ticketValido, false) { Id = 1 };
    }

    [TestMethod]
    public void RegistrarIngreso_DevuelveVisitaCreada()
    {
        var gestorVisitas = new Mock<IGestorVisitas>(MockBehavior.Strict);
        gestorVisitas.Setup(g => g.RegistrarIngreso(
                It.IsAny<string>(),
                It.IsAny<Guid>(),
                It.IsAny<int>()))
            .Returns(_visita!);

        _controladorVisitas = CrearControladorConGestor(gestorVisitas);
        var request = CrearRequest("Ticket", _ticketValido!.QR, _atraccionValida.Id);

        var resultado = _controladorVisitas.CrearVisita(request).Result as CreatedResult;
        var respuesta = resultado.Value as CrearVisitaResponse;
        gestorVisitas.VerifyAll();
        Assert.AreEqual(_visita.Id, respuesta.Id);
    }

    [TestMethod]
    public void RegistrarIngreso_DevuelveVisitaConDatosOk()
    {
        var gestorVisitas = new Mock<IGestorVisitas>(MockBehavior.Strict);
        gestorVisitas.Setup(g => g.RegistrarIngreso(
                It.IsAny<string>(),
                It.IsAny<Guid>(),
                It.IsAny<int>()))
            .Returns(_visita!);

        _controladorVisitas = CrearControladorConGestor(gestorVisitas);
        var request = CrearRequest("Ticket", _ticketValido!.QR, _atraccionValida.Id);

        var resultado = _controladorVisitas.CrearVisita(request).Result as CreatedResult;
        var respuesta = resultado.Value as CrearVisitaResponse;
        gestorVisitas.VerifyAll();
        Assert.AreEqual(_visita.FechaYHoraIngreso, respuesta.FechaYHoraIngreso);
        Assert.AreEqual($"{_visita.Visitante.Nombre} {_visita.Visitante.Apellido} ({_visita.Visitante.Email})", respuesta.Visitante);
        Assert.AreEqual(_visita.AtraccionVisitada.Id, respuesta.AtraccionVisitada);
        Assert.AreEqual(_visita.FueDuranteEventoEspecial, respuesta.FueDuranteEventoEspecial);
    }

    [TestMethod]
    public void RegistrarEgreso_DevuelveVisitaConFechaFin()
    {
        var gestorVisitas = new Mock<IGestorVisitas>(MockBehavior.Strict);
        _visita.FechaYHoraEgreso = DateTime.Today; // Simular visita con fecha de egreso
        gestorVisitas.Setup(g => g.RegistrarEgreso(
                It.IsAny<string>(),
                It.IsAny<Guid>(),
                It.IsAny<int>()))
            .Returns(_visita!);

        _controladorVisitas = CrearControladorConGestor(gestorVisitas);
        var request = CrearRequest("Ticket", _ticketValido!.QR, _atraccionValida.Id);

        var resultado = _controladorVisitas.RegistrarEgreso(request).Result as OkObjectResult;
        var respuesta = resultado.Value as EgresoVisitaResponse;
        gestorVisitas.VerifyAll();
        Assert.AreEqual(_visita.FechaYHoraEgreso, respuesta.FechaHoraEgreso);
    }

    [TestMethod]
    public void RegistrarEgreso_DevuelveVisitaConDatosOk()
    {
        var gestorVisitas = new Mock<IGestorVisitas>(MockBehavior.Strict);
        _visita.FechaYHoraEgreso = DateTime.Today; // Simular visita con fecha de egreso
        gestorVisitas.Setup(g => g.RegistrarEgreso(
                It.IsAny<string>(),
                It.IsAny<Guid>(),
                It.IsAny<int>()))
            .Returns(_visita!);

        _controladorVisitas = CrearControladorConGestor(gestorVisitas);
        var request = CrearRequest("Ticket", _ticketValido!.QR, _atraccionValida.Id);

        var resultado = _controladorVisitas.RegistrarEgreso(request).Result as OkObjectResult;
        var respuesta = resultado.Value as EgresoVisitaResponse;
        gestorVisitas.VerifyAll();
        Assert.AreEqual(_visita.Id, respuesta.Id);
        Assert.AreEqual(_visita.FechaYHoraIngreso, respuesta.FechaYHoraIngreso);
        Assert.AreEqual($"{_visita.Visitante.Nombre} {_visita.Visitante.Apellido} ({_visita.Visitante.Email})", respuesta.Visitante);
        Assert.AreEqual(_visita.AtraccionVisitada.Id, respuesta.AtraccionVisitada);
        Assert.AreEqual(_visita.FueDuranteEventoEspecial, respuesta.FueDuranteEventoEspecial);
    }

    [TestMethod]
    public void ObtenerReporteDeUsoAtracciones_DevuelveReporteCorrecto()
    {
        var gestorVisitas = new Mock<IGestorVisitas>(MockBehavior.Strict);
        var fechaInicio = new DateTime(2025, 1, 1);
        var fechaFin = new DateTime(2025, 1, 31);
        var reporteMock = new List<(int IdAtraccion, string NombreAtraccion, int CantidadVisitas)>
        {
            (1, "Montaña Rusa", 5),
            (2, "Simulador 3D", 3)
        };
        gestorVisitas.Setup(g => g.GenerarReporteUsoAtracciones(fechaInicio, fechaFin))
            .Returns(reporteMock);
        _controladorVisitas = CrearControladorConGestor(gestorVisitas);

        var resultado = _controladorVisitas.ObtenerReporteDeUsoAtracciones(fechaInicio, fechaFin).Result as OkObjectResult;
        var respuesta = resultado.Value as ReporteDeUsoResponse;

        gestorVisitas.VerifyAll();
        Assert.AreEqual("Montaña Rusa", respuesta.Reporte.First().NombreAtraccion);
        Assert.AreEqual(1, respuesta.Reporte.First().IdAtraccion);
        Assert.AreEqual(5, respuesta.Reporte.First().CantidadVisitas);
    }

    [TestMethod]
    public void ObtenerReporteDeUsoAtracciones_SinReporte_DevuelveReporteSinDatos()
    {
        var gestorVisitas = new Mock<IGestorVisitas>(MockBehavior.Strict);
        var fechaInicio = new DateTime(2025, 1, 1);
        var fechaFin = new DateTime(2025, 1, 31);
        var reporteMock = new List<(int IdAtraccion, string NombreAtraccion, int CantidadVisitas)> { };
        gestorVisitas.Setup(g => g.GenerarReporteUsoAtracciones(fechaInicio, fechaFin))
            .Returns(reporteMock);
        _controladorVisitas = CrearControladorConGestor(gestorVisitas);

        var resultado = _controladorVisitas.ObtenerReporteDeUsoAtracciones(fechaInicio, fechaFin).Result as OkObjectResult;
        var respuesta = resultado.Value as ReporteDeUsoResponse;

        gestorVisitas.VerifyAll();
        Assert.AreEqual(0, respuesta.Reporte.Count);
    }

    private ControladorVisitas CrearControladorConGestor(Mock<IGestorVisitas> gestor, Usuario? usuario = null)
    {
        var controlador = new ControladorVisitas(gestor.Object);
        controlador.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        if(usuario != null)
        {
            controlador.ControllerContext.HttpContext.Items["usuario"] = usuario;
        }

        return controlador;
    }

    private VisitaRequest CrearRequest(string tipo, Guid identificador, int idAtraccion)
    {
        return new VisitaRequest { TipoIdentificador = tipo, Identificador = identificador, IdAtraccion = idAtraccion };
    }
}
