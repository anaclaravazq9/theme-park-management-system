using Dominio;
using Dominio.Enums;
using IRepositorios;
using Microsoft.Data.Sqlite;
using Repositorios;
using Repositorios.Contexto;
using Tests.RepositoriosTests.Contexto;

namespace Tests.RepositoriosTests;
[TestClass]
public class RepositorioVisitasTests
{
    private SqliteConnection? _connection;
    private ParqueContext? _contexto;
    private IRepositorio<Visita>? _repo;

    private IRepositorio<Usuario>? _repositorioUsuarios;
    private Usuario? _usuario;

    private readonly EventoEspecial _evento = new EventoEspecial("Noche de churros", DateTime.Today.AddDays(1), 1, 10);
    private IRepositorio<EventoEspecial>? _repositorioEventos;

    private readonly Atraccion _atraccionValida = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 5, 100,
        "Una montaña rusa divertida con forma de gusano.");
    private IRepositorio<Atraccion>? _repositorioAtracciones;

    private readonly Ticket _ticketGeneral = new TicketGeneral(DateTime.Today);
    private Ticket? _ticketEspecial;

    [TestInitialize]
    public void Setup()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection);
        _repo = new RepositorioVisitas(_contexto);

        _repositorioUsuarios = new RepositorioUsuarios(_contexto);
        var roles = new List<TipoRol> { TipoRol.Visitante, TipoRol.Operador };
        _usuario = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles, new DateTime(2003, 4, 5), NivelMembresia.Vip);
        _repositorioUsuarios.Agregar(_usuario);

        _repositorioAtracciones = new RepositorioAtracciones(_contexto);
        _repositorioAtracciones.Agregar(_atraccionValida);

        _evento.AtraccionesIncluidas = [_atraccionValida];
        _repositorioEventos = new RepositorioEventosEspeciales(_contexto);
        _repositorioEventos.Agregar(_evento);

        _ticketEspecial = new TicketEspecial(DateTime.Today.AddDays(1), _evento);
    }

    [TestMethod]
    public void Constructor_InicializaRepositorio()
    {
        Assert.IsNotNull(_repo);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _contexto.Database.EnsureDeleted();
        _connection.Close();
    }

    [TestMethod]
    public void Obtener_VisitaExistente_RetornaVisita()
    {
        _usuario.AgregarTicket(_ticketGeneral);
        _repositorioUsuarios.Actualizar(_usuario);
        ReiniciarContexto();

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == _atraccionValida.Id);
        var ticket = _repositorioUsuarios.Obtener(u => u.Id == _usuario.Id).Tickets.First();
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == _usuario!.Id)!;
        var visita = new Visita(DateTime.Today, usuario, atraccion, ticket, false);
        _repo?.Agregar(visita);
        ReiniciarContexto();

        var visitaObtenida = _repo!.Obtener(v => v.Id == visita.Id);

        Assert.AreEqual(visita.Id, visitaObtenida!.Id);
    }

    [TestMethod]
    public void Obtener_VisitaExistente_RetornaVisitaConUsuario()
    {
        _usuario.AgregarTicket(_ticketGeneral);
        _repositorioUsuarios.Actualizar(_usuario);
        ReiniciarContexto();

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == _atraccionValida.Id);
        var ticket = _repositorioUsuarios.Obtener(u => u.Id == _usuario.Id).Tickets.First();
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == _usuario!.Id)!;
        var visita = new Visita(DateTime.Today, usuario, atraccion, ticket, false);
        _repo?.Agregar(visita);
        ReiniciarContexto();

        var visitaObtenida = _repo!.Obtener(v => v.Id == visita.Id);
        var usuarioObtenido = visitaObtenida!.Visitante;

        Assert.AreEqual(_usuario.Id, usuarioObtenido.Id);
    }

    [TestMethod]
    public void Obtener_VisitaExistente_RetornaVisitaConAtraccion()
    {
        _usuario.AgregarTicket(_ticketGeneral);
        _repositorioUsuarios.Actualizar(_usuario);
        ReiniciarContexto();

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == _atraccionValida.Id);
        var ticket = _repositorioUsuarios.Obtener(u => u.Id == _usuario.Id).Tickets.First();
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == _usuario!.Id)!;
        var visita = new Visita(DateTime.Today, usuario, atraccion, ticket, false);
        _repo?.Agregar(visita);
        ReiniciarContexto();

        var visitaObtenida = _repo!.Obtener(v => v.Id == visita.Id);
        var atraccionObtenida = visitaObtenida!.AtraccionVisitada;

        Assert.AreEqual(_atraccionValida.Id, atraccionObtenida.Id);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaVisitas()
    {
        _usuario.AgregarTicket(_ticketGeneral);
        _repositorioUsuarios.Actualizar(_usuario);
        ReiniciarContexto();

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == _atraccionValida.Id);
        var ticket = _repositorioUsuarios.Obtener(u => u.Id == _usuario.Id).Tickets.First();
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == _usuario!.Id)!;
        var visita = new Visita(DateTime.Today, usuario, atraccion, ticket, false);
        _repo?.Agregar(visita);
        ReiniciarContexto();

        var visitaObtenida = _repo!.ObtenerTodos().First();

        Assert.AreEqual(visita.Id, visitaObtenida!.Id);
    }

    [TestMethod]
    public void ObtenerTodos_ConPredicado_RetornaVisitasQueCumplen()
    {
        _usuario.AgregarTicket(_ticketGeneral);
        _repositorioUsuarios.Actualizar(_usuario);
        ReiniciarContexto();

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == _atraccionValida.Id);
        var ticket = _repositorioUsuarios.Obtener(u => u.Id == _usuario.Id).Tickets.First();
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == _usuario!.Id)!;
        var visita = new Visita(DateTime.Today, usuario, atraccion, ticket, false);
        _repo?.Agregar(visita);
        ReiniciarContexto();

        var visitasObtenidas = _repo!.ObtenerTodos(v => v.Id == 1000000);

        Assert.AreEqual(0, visitasObtenidas.Count);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaVisitasConUsuario()
    {
        _usuario.AgregarTicket(_ticketGeneral);
        _repositorioUsuarios.Actualizar(_usuario);
        ReiniciarContexto();

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == _atraccionValida.Id);
        var ticket = _repositorioUsuarios.Obtener(u => u.Id == _usuario.Id).Tickets.First();
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == _usuario!.Id)!;
        var visita = new Visita(DateTime.Today, usuario, atraccion, ticket, false);
        _repo?.Agregar(visita);
        ReiniciarContexto();

        var visitaObtenida = _repo!.ObtenerTodos().First();
        var usuarioObtenido = visitaObtenida!.Visitante;

        Assert.AreEqual(_usuario.Id, usuarioObtenido.Id);
    }

    [TestMethod]
    public void ObtenerTodos_RetornaVisitasConAtraccion()
    {
        _usuario.AgregarTicket(_ticketGeneral);
        _repositorioUsuarios.Actualizar(_usuario);
        ReiniciarContexto();

        var atraccion = _repositorioAtracciones.Obtener(a => a.Id == _atraccionValida.Id);
        var ticket = _repositorioUsuarios.Obtener(u => u.Id == _usuario.Id).Tickets.First();
        var usuario = _repositorioUsuarios.Obtener(u => u.Id == _usuario!.Id)!;
        var visita = new Visita(DateTime.Today, usuario, atraccion, ticket, false);
        _repo?.Agregar(visita);
        ReiniciarContexto();

        var visitaObtenida = _repo!.ObtenerTodos().First();
        var atraccionObtenida = visitaObtenida!.AtraccionVisitada;

        Assert.AreEqual(_atraccionValida.Id, atraccionObtenida.Id);
    }

    private void ReiniciarContexto()
    {
        // Reiniciar el contexto para simular BDD real
        _contexto.Dispose();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection!);
        _repo = new RepositorioVisitas(_contexto);
        _repositorioUsuarios = new RepositorioUsuarios(_contexto);
        _repositorioAtracciones = new RepositorioAtracciones(_contexto);
        _repositorioEventos = new RepositorioEventosEspeciales(_contexto);
        _repositorioEventos = new RepositorioEventosEspeciales(_contexto);
    }
}
