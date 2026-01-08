using Dominio;
using Dominio.Enums;
using IRepositorios;
using Microsoft.Data.Sqlite;
using Repositorios;
using Repositorios.Contexto;
using Tests.RepositoriosTests.Contexto;

namespace Tests.RepositoriosTests;

[TestClass]
public class RepositorioUsuariosTests
{
    private SqliteConnection? _connection;
    private ParqueContext? _contexto;
    private IRepositorio<Usuario>? _repo;
    private Usuario? _usuario;
    private readonly EventoEspecial _eventoValido = new EventoEspecial("Noche de churros", DateTime.Today.AddDays(1), 1, 10) { Id = 1 };
    private readonly Atraccion _atraccionValida = new Atraccion("Gusano loco", TipoDeAtraccion.MontanaRusa, 5, 100, "Una montaña rusa divertida con forma de gusano.") { Id = 1 };
    private readonly Incidencia _incidenciaValida = new Incidencia("Incidencia", "Incidencia", DateTime.Today, null) { Id = 1 };

    [TestInitialize]
    public void Setup()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection);
        _repo = new RepositorioUsuarios(_contexto);

        var roles = new List<TipoRol> { TipoRol.Visitante, TipoRol.Operador };
        _usuario = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles, new DateTime(2003, 4, 5), NivelMembresia.Vip);
        _eventoValido.AtraccionesIncluidas = [_atraccionValida];
        _atraccionValida.AgregarIncidenciaActiva(_incidenciaValida);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _contexto.Database.EnsureDeleted();
        _connection.Close();
    }

    [TestMethod]
    public void Constructor_InicializaRepositorio()
    {
        Assert.IsNotNull(_repo);
    }

    [TestMethod]
    public void ObtenerUsuario_Existente_RetornaUsuario()
    {
        _repo.Agregar(_usuario!);

        ReiniciarContexto();

        var obtenido = _repo.Obtener(u => u.Id == _usuario.Id);

        Assert.AreEqual("Marcos", obtenido.Nombre);
    }

    [TestMethod]
    public void ObtenerUsuario_ConTicket_RetornaConTicket()
    {
        var ticket = new TicketGeneral(DateTime.Today);
        _usuario.AgregarTicket(ticket);

        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var obtenido = _repo.Obtener(u => u.Nombre == "Marcos");
        Assert.AreEqual(ticket.Id, obtenido.Tickets.First().Id);
    }

    [TestMethod]
    public void ObtenerUsuario_ConTicketEspecial_RetornaConEventoDelTicket()
    {
        Ticket ticket = new TicketEspecial(DateTime.Today.AddDays(1), _eventoValido);
        _usuario.AgregarTicket(ticket);

        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var obtenido = _repo.Obtener(u => u.Nombre == "Marcos");
        var ticketObtenido = obtenido.Tickets.First() as TicketEspecial;
        Assert.AreEqual(_eventoValido.Id, ticketObtenido.EventoEspecial.Id);
    }

    [TestMethod]
    public void ObtenerUsuario_ConTicketEspecial_RetornaConAtraccionDelEvento()
    {
        Ticket ticket = new TicketEspecial(DateTime.Today.AddDays(1), _eventoValido);
        _usuario.AgregarTicket(ticket);

        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var obtenido = _repo.Obtener(u => u.Nombre == "Marcos");
        var ticketObtenido = obtenido.Tickets.First() as TicketEspecial;
        var eventoObtenido = ticketObtenido.EventoEspecial;
        Assert.AreEqual(_atraccionValida.Id, eventoObtenido.AtraccionesIncluidas.First().Id);
    }

    [TestMethod]
    public void ObtenerUsuario_ConTicketEspecial_RetornaConIncidenciaDeAtraccionDelEvento()
    {
        Ticket ticket = new TicketEspecial(DateTime.Today.AddDays(1), _eventoValido);
        _usuario.AgregarTicket(ticket);

        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var obtenido = _repo.Obtener(u => u.Nombre == "Marcos");
        var ticketObtenido = obtenido.Tickets.First() as TicketEspecial;
        var eventoObtenido = ticketObtenido.EventoEspecial;
        var atraccionObtenida = eventoObtenido.AtraccionesIncluidas.First();
        Assert.AreEqual(_incidenciaValida.Id, atraccionObtenida.IncidenciasActivas.First().Id);
    }

    [TestMethod]
    public void ObtenerTodosLosUsuarios_RetornaTodosLosUsuarios()
    {
        var otroUsuario =
            Usuario.CrearVisitante("Ana", "Gómez", "ana@gmail.com", "contraaaaa", new DateTime(2001, 01, 01));
        _repo.Agregar(_usuario!);
        _repo.Agregar(otroUsuario);

        ReiniciarContexto();

        var usuarios = _repo.ObtenerTodos();
        var usuariosObtenidos = usuarios.Where(u => u.Id == _usuario.Id || u.Id == otroUsuario.Id).ToList();

        Assert.AreEqual(2, usuariosObtenidos.Count);
    }

    [TestMethod]
    public void ObtenerTodosLosUsuarios_ConPredicado_RetornaTodosLosUsuariosQueCumplen()
    {
        var otroUsuario =
            Usuario.CrearVisitante("Ana", "Gómez", "ana@gmail.com", "contraaaaa", new DateTime(2001, 01, 01));
        _repo.Agregar(_usuario!);
        _repo.Agregar(otroUsuario);

        ReiniciarContexto();

        var usuarios = _repo.ObtenerTodos(u => u.Email == "ana@gmail.com");

        Assert.AreEqual(1, usuarios.Count);
    }

    [TestMethod]
    public void ObtenerTodosLosUsuarios_SiTieneTicket_RetornaConTicket()
    {
        var ticket = new TicketGeneral(DateTime.Today);
        _usuario.AgregarTicket(ticket);
        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var usuarios = _repo.ObtenerTodos();
        var usuarioObtenido = usuarios.FirstOrDefault(u => u.Id == _usuario.Id);

        Assert.AreEqual(ticket.Id, usuarioObtenido.Tickets.First().Id);
    }

    [TestMethod]
    public void ObtenerTodosLosUsuarios_SiTieneTicketEspecial_RetornaConEvento()
    {
        var ticket = new TicketEspecial(DateTime.Today.AddDays(1), _eventoValido) { Id = 2 };
        _usuario.AgregarTicket(ticket);
        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var usuarios = _repo.ObtenerTodos();
        var usuarioObtenido = usuarios.FirstOrDefault(u => u.Id == _usuario.Id);

        var ticketObtenido = usuarioObtenido.Tickets.First() as TicketEspecial;
        Assert.AreEqual(_eventoValido.Id, ticketObtenido.EventoEspecial.Id);
    }

    [TestMethod]
    public void ObtenerTodosLosUsuarios_SiTieneTicketEspecial_RetornaConAtraccionDelEvento()
    {
        var ticket = new TicketEspecial(DateTime.Today.AddDays(1), _eventoValido) { Id = 2 };
        _usuario.AgregarTicket(ticket);
        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var usuarios = _repo.ObtenerTodos();
        var usuarioObtenido = usuarios.FirstOrDefault(u => u.Id == _usuario.Id);

        var ticketObtenido = usuarioObtenido.Tickets.First() as TicketEspecial;
        var eventoObtenido = ticketObtenido.EventoEspecial;
        Assert.AreEqual(_atraccionValida.Id, eventoObtenido.AtraccionesIncluidas.First().Id);
    }

    [TestMethod]
    public void ObtenerTodosLosUsuarios_SiTieneTicketEspecial_RetornaConIncidenciaDeAtraccionDelEvento()
    {
        var ticket = new TicketEspecial(DateTime.Today.AddDays(1), _eventoValido) { Id = 2 };
        _usuario.AgregarTicket(ticket);
        _repo.Agregar(_usuario);

        ReiniciarContexto();

        var usuarios = _repo.ObtenerTodos();
        var usuarioObtenido = usuarios.FirstOrDefault(u => u.Id == _usuario.Id);

        var ticketObtenido = usuarioObtenido.Tickets.First() as TicketEspecial;
        var eventoObtenido = ticketObtenido.EventoEspecial;
        var atraccionObtenida = eventoObtenido.AtraccionesIncluidas.First();
        Assert.AreEqual(_incidenciaValida.Id, atraccionObtenida.IncidenciasActivas.First().Id);
    }

    private void ReiniciarContexto()
    {
        // Reiniciar el contexto para simular BDD real
        _contexto.Dispose();
        _contexto = ParqueContextFactory.CrearContextoEnMemoria(_connection!);
        _repo = new RepositorioUsuarios(_contexto);
    }
}
