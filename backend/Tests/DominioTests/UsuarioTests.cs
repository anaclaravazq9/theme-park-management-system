using Dominio;
using Dominio.Enums;
using Excepciones;
using Utilidades;

namespace Tests.DominioTests;

[TestClass]
public class UsuarioTests
{
    private Usuario _visitante = null;
    private Usuario _usuarioOperadorYVisitante = null;
    private readonly DateTime _fechaNacimientoValida = new DateTime(2003, 4, 5);
    private readonly string _nombreValido = "Juan";
    private readonly string _apellidoValido = "Perez";
    private readonly string _emailValido = "juan@perez.com";
    private readonly string _contrasenaValida = "contra123$";

    [TestInitialize]
    public void Setup()
    {
        _visitante = Usuario.CrearVisitante(_nombreValido, _apellidoValido, _emailValido, _contrasenaValida,
            _fechaNacimientoValida);

        var roles = new List<TipoRol> { TipoRol.Visitante, TipoRol.Operador };
        _usuarioOperadorYVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            _fechaNacimientoValida, NivelMembresia.Vip);
    }

    [TestMethod]
    public void CrearVisitante_InicializaVisitante()
    {
        Assert.AreEqual("Juan", _visitante.Nombre);
        Assert.AreEqual("Perez", _visitante.Apellido);
        Assert.AreEqual("juan@perez.com", _visitante.Email);
        Assert.AreEqual(_fechaNacimientoValida, _visitante.FechaNacimiento);
        Assert.IsTrue(_visitante.TieneRol(TipoRol.Visitante));
        Assert.AreEqual(NivelMembresia.Estandar, _visitante.Membresia);
    }

    [TestMethod]
    public void CrearVisitante_InicializaPulsera()
    {
        Assert.AreNotEqual(Guid.Empty, _visitante.Pulsera);
    }

    [TestMethod]
    public void CrearVisitante_InicializaPulserasUnicas()
    {
        var visitante2 =
            Usuario.CrearVisitante("Ana", "Martinez", "ana@martinez.com", "contra123$", _fechaNacimientoValida);
        Assert.AreNotEqual(_visitante.Pulsera, visitante2.Pulsera);
    }

    [TestMethod]
    public void CrearVisitante_InicializaTickets()
    {
        Assert.AreEqual(0, _visitante.Tickets.Count);
    }

    [TestMethod]
    public void CrearVisitante_InicializaHistorialPuntuacion()
    {
        Assert.AreEqual(0, _visitante.HistorialPuntuacion.Count);
    }

    [TestMethod]
    public void AsignarId_AsignaValorCorrectamente()
    {
        _visitante.Id = 1;
        Assert.AreEqual(1, _visitante.Id);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaUsuarioConRoles()
    {
        Assert.AreEqual("Marcos", _usuarioOperadorYVisitante.Nombre);
        Assert.AreEqual("López", _usuarioOperadorYVisitante.Apellido);
        Assert.AreEqual("marcos@lopez.com", _usuarioOperadorYVisitante.Email);
        Assert.AreEqual(_fechaNacimientoValida, _usuarioOperadorYVisitante.FechaNacimiento);
        Assert.AreEqual(2, _usuarioOperadorYVisitante.Roles.Count);
        Assert.IsTrue(_usuarioOperadorYVisitante.TieneRol(TipoRol.Operador));
        Assert.IsTrue(_usuarioOperadorYVisitante.TieneRol(TipoRol.Visitante));
        Assert.AreEqual(NivelMembresia.Vip, _usuarioOperadorYVisitante.Membresia);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaTickets()
    {
        Assert.AreEqual(0, _usuarioOperadorYVisitante.Tickets.Count);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaHistorialPuntuacion()
    {
        Assert.AreEqual(0, _usuarioOperadorYVisitante.HistorialPuntuacion.Count);
    }

    [TestMethod]
    public void Constructor_ConParametros_InicializaPulseraSiTieneRolVisitante()
    {
        Assert.AreNotEqual(Guid.Empty, _usuarioOperadorYVisitante.Pulsera);
    }

    [TestMethod]
    public void Constructor_ConParametros_NoInicializaPulseraSiNoTieneRolVisitante()
    {
        var roles = new List<TipoRol> { TipoRol.Operador };
        var usuario = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles, null,
            null);
        Assert.AreEqual(null, usuario.Pulsera);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_DaErrorSiEsVisitanteSinFechaNacimiento()
    {
        var roles = new List<TipoRol> { TipoRol.Visitante, TipoRol.Operador };
        new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles, null, NivelMembresia.Premium);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_DaErrorSiEsVisitanteSinMembresia()
    {
        var roles = new List<TipoRol> { TipoRol.Visitante, TipoRol.Operador };
        new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles, _fechaNacimientoValida, null);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    public void Constructor_ConParametros_NoPuedeAsignarFechaSiNoEsVisitante(TipoRol tipo)
    {
        var roles = new List<TipoRol> { tipo };
        _ = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles, _fechaNacimientoValida,
            NivelMembresia.Premium);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    public void Constructor_ConParametros_NoPuedeAsignarMembresiaSiNoEsVisitante(TipoRol tipo)
    {
        var roles = new List<TipoRol> { tipo };
        _ = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles, _fechaNacimientoValida,
            NivelMembresia.Premium);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    [DataRow("nombre", 101)]
    [DataRow("apellido", 101)]
    [DataRow("email", 92)]
    [DataRow("contrasena", 101)]
    public void CrearVisitante_ValidaCampos_MaximoCaracteres(string campo, int longitud)
    {
        var nombre = "Juan";
        var apellido = "Perez";
        var email = "juan@perez.com";
        var contrasena = "contra123$";

        if(campo == "nombre")
        {
            nombre = new string('a', longitud);
        }
        else if(campo == "apellido")
        {
            apellido = new string('a', longitud);
        }
        else if(campo == "email")
        {
            email = new string('a', longitud) + "@test.com";
        }
        else if(campo == "contrasena")
        {
            contrasena = new string('a', longitud);
        }

        Usuario.CrearVisitante(nombre, apellido, email, contrasena, _fechaNacimientoValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    [DataRow("nombre", 101)]
    [DataRow("apellido", 101)]
    [DataRow("email", 92)]
    [DataRow("contrasena", 101)]
    public void Constructor_ConParametros_ValidaCampos_MaximoCaracteres(string campo, int longitud)
    {
        var nombre = "Juan";
        var apellido = "Perez";
        var email = "juan@perez.com";
        var contrasena = "contra123$";

        if(campo == "nombre")
        {
            nombre = new string('a', longitud);
        }
        else if(campo == "apellido")
        {
            apellido = new string('a', longitud);
        }
        else if(campo == "email")
        {
            email = new string('a', longitud) + "@test.com";
        }
        else if(campo == "contrasena")
        {
            contrasena = new string('a', longitud);
        }

        var roles = new List<TipoRol> { TipoRol.Administrador, TipoRol.Operador };
        new Usuario(nombre, apellido, email, contrasena, roles, _fechaNacimientoValida, NivelMembresia.Premium);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    [DataRow("nombre")]
    [DataRow("apellido")]
    [DataRow("email")]
    [DataRow("contrasena")]
    public void CrearVisitante_ValidaCampos_NoVacios(string campo)
    {
        var nombre = "Juan";
        var apellido = "Perez";
        var email = "juan@perez.com";
        var contrasena = "contra123$";

        if(campo == "nombre")
        {
            nombre = string.Empty;
        }
        else if(campo == "apellido")
        {
            apellido = string.Empty;
        }
        else if(campo == "email")
        {
            email = string.Empty;
        }
        else if(campo == "contrasena")
        {
            contrasena = string.Empty;
        }

        Usuario.CrearVisitante(nombre, apellido, email, contrasena, _fechaNacimientoValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    [DataRow("nombre")]
    [DataRow("apellido")]
    [DataRow("email")]
    [DataRow("contrasena")]
    public void Constructor_ConParametros_ValidaCampos_NoVacios(string campo)
    {
        var nombre = "Juan";
        var apellido = "Perez";
        var email = "juan@perez.com";
        var contrasena = "contra123$";

        if(campo == "nombre")
        {
            nombre = string.Empty;
        }
        else if(campo == "apellido")
        {
            apellido = string.Empty;
        }
        else if(campo == "email")
        {
            email = string.Empty;
        }
        else if(campo == "contrasena")
        {
            contrasena = string.Empty;
        }

        var roles = new List<TipoRol> { TipoRol.Administrador, TipoRol.Operador };
        new Usuario(nombre, apellido, email, contrasena, roles, _fechaNacimientoValida, NivelMembresia.Premium);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Crear_Visitante_ValidaEmail_FormatoCorrecto()
    {
        Usuario.CrearVisitante("Juan", "Perez", "juan.perez.com", "contra123$", _fechaNacimientoValida);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaEmail_FormatoCorrecto()
    {
        var roles = new List<TipoRol> { TipoRol.Administrador, TipoRol.Operador };
        new Usuario("Juan", "Perez", "juan.perez.com", "contra123$", roles, _fechaNacimientoValida,
            NivelMembresia.Premium);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaQueTengaRoles()
    {
        var roles = new List<TipoRol> { };
        new Usuario("Juan", "Perez", "juan@perez.com", "contra123$", roles);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void Constructor_ConParametros_ValidaQueRolesNoSeaNull()
    {
        new Usuario("Juan", "Perez", "juan@perez.com", "contra123$", null);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ConParametros_ValidaRol()
    {
        var roles = new List<TipoRol> { (TipoRol)999 };
        new Usuario("Juan", "Perez", "juan@perez.com", "contra123$", roles);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionDeArgumento))]
    public void Constructor_ConParametros_ValidaMembresia()
    {
        var roles = new List<TipoRol> { TipoRol.Visitante };
        new Usuario("Juan", "Perez", "juan@perez.com", "contra123$", roles, _fechaNacimientoValida, (NivelMembresia)999);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioConMismoNombre()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual("Pedro", usuarioParaActualizar.Nombre);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioConMismoApellido()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual("Pérez", usuarioParaActualizar.Apellido);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioConMismoEmail()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual("pedro@perez.com", usuarioParaActualizar.Email);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioConMismaFechaNacimiento()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual(_fechaNacimientoValida, usuarioParaActualizar.FechaNacimiento);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioSinRoles()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual(0, usuarioParaActualizar.Roles.Count);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioSinMembresia()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual(null, usuarioParaActualizar.Membresia);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioSinPulsera()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual(null, usuarioParaActualizar.Pulsera);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioSinTickets()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual(0, usuarioParaActualizar.Tickets.Count);
    }

    [TestMethod]
    public void CrearParaActualizar_DevuelveUsuarioSinPuntos()
    {
        var usuarioParaActualizar = Usuario.CrearParaActualizar("Pedro", "Pérez", "pedro@perez.com", _fechaNacimientoValida);
        Assert.AreEqual(0, usuarioParaActualizar.HistorialPuntuacion.Count);
    }

    [TestMethod]
    public void SeActualizaElNombreDeUnUsuarioCorrectamente()
    {
        var usuarioConOtroNombre = Usuario.CrearParaActualizar("Lucas", "Perez", "juan@perez.com", _fechaNacimientoValida);
        usuarioConOtroNombre.Id = _visitante.Id;

        _visitante.Actualizar(usuarioConOtroNombre, "contra123$");
        Assert.AreEqual("Lucas", _visitante.Nombre);
    }

    [TestMethod]
    public void SeActualizaElApellidoDeUnUsuarioCorrectamente()
    {
        var usuarioConOtroApellido = Usuario.CrearParaActualizar("Juan", "González", "juan@perez.com", _fechaNacimientoValida);
        usuarioConOtroApellido.Id = _visitante.Id;

        _visitante.Actualizar(usuarioConOtroApellido, "contra123$");
        Assert.AreEqual("González", _visitante.Apellido);
    }

    [TestMethod]
    public void SeActualizaElEmailDeUnUsuarioCorrectamente()
    {
        var usuarioConOtroEmail = Usuario.CrearParaActualizar("Juan", "Pérez", "juan@otro.com", _fechaNacimientoValida);
        usuarioConOtroEmail.Id = _visitante.Id;

        _visitante.Actualizar(usuarioConOtroEmail, "contra123$");
        Assert.AreEqual("juan@otro.com", _visitante.Email);
    }

    [TestMethod]
    public void SeActualizaLaContrasenaDeUnUsuarioCorrectamente()
    {
        var usuarioConOtraContrasena = Usuario.CrearParaActualizar("Juan", "Pérez", "juan@perez.com", _fechaNacimientoValida);
        usuarioConOtraContrasena.Id = _visitante.Id;

        _visitante.Actualizar(usuarioConOtraContrasena, "contra12345$");
        Assert.IsTrue(_visitante.Autenticar("contra12345$"));
    }

    [TestMethod]
    public void SeActualizaLaFechaDeNacimientoDeUnVisitanteCorrectamente()
    {
        var nuevaFecha = new DateTime(2000, 1, 1);
        var usuarioConOtraFecha = Usuario.CrearParaActualizar("Juan", "Pérez", "juan@perez.com", nuevaFecha);
        usuarioConOtraFecha.Id = _visitante.Id;

        _visitante.Actualizar(usuarioConOtraFecha, "contra123$");
        Assert.AreEqual(nuevaFecha, _visitante.FechaNacimiento);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void Actualizar_NoCambiaLaFechaDeNacimientoDeUnUsuarioQueNoEsVisitante()
    {
        var roles = new List<TipoRol> { TipoRol.Operador };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null)
        { Id = 3 };

        var nuevaFecha = new DateTime(2000, 1, 1);
        var usuarioConOtraFecha = Usuario.CrearParaActualizar("Marcos", "López", "marcos@lopez.com", nuevaFecha);
        usuarioConOtraFecha.Id = usuarioNoVisitante.Id;

        usuarioNoVisitante.Actualizar(usuarioConOtraFecha, "contra123$");
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void Actualizar_ValidaQueElUsuarioActualizadoSeaElMismo()
    {
        var otroUsuario = Usuario.CrearParaActualizar(_nombreValido, _apellidoValido, _emailValido,
            _fechaNacimientoValida);
        otroUsuario.Id = 2;
        _visitante.Id = 1;
        _visitante.Actualizar(otroUsuario, _contrasenaValida);
    }

    [TestMethod]
    public void Actualizar_NoActualizaContrasena_SiNoSeIngresa()
    {
        var usuarioConOtroNombre = Usuario.CrearParaActualizar("Lucas", "Perez", "juan@perez.com", _fechaNacimientoValida);
        usuarioConOtroNombre.Id = _visitante.Id;

        _visitante.Actualizar(usuarioConOtroNombre, string.Empty);
        Assert.IsTrue(_visitante.Autenticar(_contrasenaValida));
    }

    [TestMethod]
    public void AgregarTicket_AgregaUnTicketALaListaDeTickets()
    {
        Ticket ticket = new TicketGeneral(DateTime.Today);
        _visitante.AgregarTicket(ticket);

        Assert.AreEqual(1, _visitante.Tickets.Count);
        Assert.AreEqual(ticket, _visitante.Tickets.First());
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void AgregarTicket_LanzaErrorSiUsuarioNoEsVisitante()
    {
        var roles = new List<TipoRol> { TipoRol.Operador };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null);
        Ticket ticket = new TicketGeneral(DateTime.Today);
        usuarioNoVisitante.AgregarTicket(ticket);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void AgregarTicket_LanzaErrorSiTicketNull()
    {
        _visitante.AgregarTicket(null);
    }

    [TestMethod]
    public void EliminarTicket_EliminaUnTicketDeLaListaDeTickets()
    {
        Ticket ticket = new TicketGeneral(DateTime.Today);
        _visitante.AgregarTicket(ticket);

        _visitante.EliminarTicket(ticket);

        Assert.AreEqual(0, _visitante.Tickets.Count);
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void EliminarTicket_LanzaErrorSiUsuarioNoEsVisitante()
    {
        var roles = new List<TipoRol> { TipoRol.Operador };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null);
        Ticket ticket = new TicketGeneral(DateTime.Today);
        usuarioNoVisitante.EliminarTicket(ticket);
    }

    [ExpectedException(typeof(ExcepcionDeArgumento))]
    [TestMethod]
    public void ELiminarTicket_LanzaErrorSiTicketNull()
    {
        _visitante.EliminarTicket(null);
    }

    [TestMethod]
    public void AgregarRegistroPuntuacion_AgregaRegistro()
    {
        var registrosVisitante = _visitante.HistorialPuntuacion.Count;

        _visitante.AgregarRegistroPuntuacion(DateTime.Today, 10, "misión", "Atracción");

        Assert.AreEqual(registrosVisitante + 1, _visitante.HistorialPuntuacion.Count);
    }

    [TestMethod]
    public void AgregarRegistroPuntuacion_AgregaRegistro_ConPuntosOk()
    {
        _visitante.AgregarRegistroPuntuacion(DateTime.Today, 10, "misión", "Atracción");

        Assert.AreEqual(10, _visitante.HistorialPuntuacion.Last().Puntos);
    }

    [TestMethod]
    public void ObtenerPuntos_RetornaCeroSiNoTienePuntos()
    {
        var puntos = _visitante.ObtenerPuntos();

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    public void ObtenerPuntaje_RetornaPuntajeSiHayPuntos()
    {
        _visitante.AgregarRegistroPuntuacion(DateTime.Today, 10, "misión", "Atracción");
        var puntos = _visitante.ObtenerPuntos();

        Assert.AreEqual(10, puntos);
    }

    [TestMethod]
    public void ObtenerPuntosPorDia_RetornaPuntajeSiHayPuntos()
    {
        DateTime dia = DateTime.Today.AddDays(2);
        _visitante.AgregarRegistroPuntuacion(DateTime.Today, 10, "misión", "Atracción");
        _visitante.AgregarRegistroPuntuacion(dia, 10, "misión", "Atracción");
        var puntos = _visitante.ObtenerPuntosGanadosPorDia(dia);

        Assert.AreEqual(10, puntos);
    }

    [TestMethod]
    public void ObtenerPuntosPorDia_RetornaCero_SiNoHayPuntos()
    {
        DateTime dia = DateTime.Today.AddDays(2);
        _visitante.AgregarRegistroPuntuacion(DateTime.Today, 10, "misión", "Atracción");
        var puntos = _visitante.ObtenerPuntosGanadosPorDia(dia);

        Assert.AreEqual(0, puntos);
    }

    [TestMethod]
    public void ObtenerPuntosPorDia_RetornaCero_SiNoSeGanaronPuntos()
    {
        DateTime dia = DateTime.Today.AddDays(2);
        _visitante.AgregarRegistroPuntuacion(dia, -10, "misión", "Atracción");
        var puntos = _visitante.ObtenerPuntosGanadosPorDia(dia);

        Assert.AreEqual(0, puntos);
    }

    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    [TestMethod]
    public void TieneRol_RetornaTrueSiUsuarioTieneElRol(TipoRol tipo)
    {
        var roles = new List<TipoRol> { tipo };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null);
        Assert.IsTrue(usuarioNoVisitante.TieneRol(tipo));
    }

    [TestMethod]
    public void TieneRol_RetornaTrue_SiVisitanteTieneElRolVisitante()
    {
        Assert.IsTrue(_visitante.TieneRol(TipoRol.Visitante));
    }

    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    [TestMethod]
    public void TieneRol_RetornaFalseSiUsuarioNoTieneElRol(TipoRol tipo)
    {
        var roles = new List<TipoRol> { tipo };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null);
        Assert.IsFalse(usuarioNoVisitante.TieneRol(TipoRol.Visitante));
    }

    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    [TestMethod]
    public void TieneRol_RetornaFalse_SiVisitanteNoTieneRol(TipoRol tipo)
    {
        Assert.IsFalse(_visitante.TieneRol(tipo));
    }

    [TestMethod]
    public void SuperaEdadMinima_DaTrueSiSuperaLaEdad()
    {
        Assert.IsTrue(_visitante.SuperaEdadMinima(1, DateTime.Today));
    }

    [TestMethod]
    public void SuperaEdadMinima_DaFalseSiNoSuperaLaEdad()
    {
        Assert.IsFalse(_visitante.SuperaEdadMinima(2, _visitante.FechaNacimiento.Value.AddDays(365)));
    }

    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void SuperaEdadMinima_DaErrorSiNoEsVisitante(TipoRol tipo)
    {
        var roles = new List<TipoRol> { tipo };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null);
        usuarioNoVisitante.SuperaEdadMinima(1, DateTime.Today);
    }

    [TestMethod]
    public void ObtenerTicketValido_DevuelveSiTieneTicketValido()
    {
        Ticket ticket = new TicketGeneral(DateTime.Today);
        _visitante.AgregarTicket(ticket);

        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 1 };

        Assert.AreEqual(ticket, _visitante.ObtenerTicketValido(atraccion.Id, DateTime.Today));
    }

    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void ObtenerTicketValido_DaErrorSiNoTieneTicketValido()
    {
        Ticket ticket = new TicketGeneral(DateTime.Today.AddDays(-1));
        _visitante.AgregarTicket(ticket);

        var atraccion = new Atraccion("Montaña Rusa", TipoDeAtraccion.MontanaRusa, 10, 100, string.Empty) { Id = 1 };

        _visitante.ObtenerTicketValido(atraccion.Id, DateTime.Today);
    }

    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void ObtenerTicketValido_DaErrorSiNoEsVisitante(TipoRol tipo)
    {
        var roles = new List<TipoRol> { tipo };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null);
        usuarioNoVisitante.ObtenerTicketValido(1, DateTime.Today);
    }

    [TestMethod]
    public void EqualsRetornaTrueSiLosIdsSonIguales()
    {
        _visitante.Id = 1; // se hardcodean ids para que ambos usuarios tengan el mismo id
        _usuarioOperadorYVisitante.Id = 1;

        var sonIguales = _visitante.Equals(_usuarioOperadorYVisitante);
        Assert.IsTrue(sonIguales);
    }

    [TestMethod]
    public void EqualsRetornaFalseSiLosIdsNoSonIguales()
    {
        _visitante.Id = 1;
        _usuarioOperadorYVisitante.Id = 2;

        var sonIguales = _visitante.Equals(_usuarioOperadorYVisitante);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void EqualsRetornaFalseSiElOtroObjetoEsNulo()
    {
        var sonIguales = _visitante.Equals(null);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void EqualsRetornaFalseSiUnObjetoNoEsUsuario()
    {
        var otro = 0;
        var sonIguales = _visitante.Equals(otro);
        Assert.IsFalse(sonIguales);
    }

    [TestMethod]
    public void GetHashCodeFuncionaOkCasoTrue()
    {
        _visitante.Id = 1;
        _usuarioOperadorYVisitante.Id = 1;
        Assert.AreEqual(_visitante.GetHashCode(), _usuarioOperadorYVisitante.GetHashCode());
    }

    [TestMethod]
    public void GetHashCodeFuncionaOkCasoFalse()
    {
        _visitante.Id = 1;
        var usuario3 = Usuario.CrearVisitante("Marcos", "López", "marcos@lopez.com", "contra123$", _fechaNacimientoValida);
        usuario3.Id = 2;
        Assert.AreNotEqual(usuario3.GetHashCode(), _visitante.GetHashCode());
    }

    [TestMethod]
    public void Autenticar_AutenticaContrasenaCorrecta()
    {
        Assert.IsTrue(_visitante.Autenticar("contra123$"));
    }

    [TestMethod]
    public void Autenticar_NoAutenticaContrasenaInCorrecta()
    {
        Assert.IsFalse(_visitante.Autenticar("otra123$"));
    }

    [TestMethod]
    public void SetearContrasena_CambiaLaContrasenaCorrectamente()
    {
        var contrasenaAntes = "contra123$";
        _visitante.ContrasenaEncriptada = UtilidadEncriptacion.Encriptar("otraContra");
        Assert.IsFalse(_visitante.Autenticar(contrasenaAntes));
    }

    [TestMethod]
    public void TieneTicket_DevuelveTrueSiElUsuarioTieneElTicket()
    {
        Ticket ticket = new TicketGeneral(DateTime.Today);
        _visitante.AgregarTicket(ticket);

        Assert.IsTrue(_visitante.TieneTicket(ticket.QR));
    }

    [TestMethod]
    public void TieneTicket_DevuelveFalseSiElUsuarioNoTieneElTicket()
    {
        Assert.IsFalse(_visitante.TieneTicket(Guid.NewGuid()));
    }

    [DataRow(TipoRol.Administrador)]
    [DataRow(TipoRol.Operador)]
    [ExpectedException(typeof(ExcepcionDeNegocio))]
    [TestMethod]
    public void TieneTicket_DaErrorSiNoEsVisitante(TipoRol tipo)
    {
        Ticket ticket = new TicketGeneral(DateTime.Today);
        var roles = new List<TipoRol> { tipo };
        var usuarioNoVisitante = new Usuario("Marcos", "López", "marcos@lopez.com", "contra123$", roles,
            null, null);
        usuarioNoVisitante.TieneTicket(ticket.QR);
    }

    [TestMethod]
    public void ObtenerTicketPorQr_DevuelveElTicketSiLoTiene()
    {
        Ticket ticket = new TicketGeneral(DateTime.Today);
        _visitante.AgregarTicket(ticket);

        Ticket? ticketObtenido = _visitante.ObtenerTicketPorQr(ticket.QR);
        Assert.AreEqual(ticket, ticketObtenido);
    }

    [ExpectedException(typeof(ExcepcionNoEncontrado))]
    [TestMethod]
    public void ObtenerTicketPorQr_DaErrorSiNoTieneElTicket()
    {
        _visitante.ObtenerTicketPorQr(Guid.NewGuid());
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaUsuario()
    {
        var usuario = new Usuario();
        Assert.IsNotNull(usuario);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaListaRoles()
    {
        var usuario = new Usuario();
        Assert.IsNotNull(usuario.Roles);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaListaTickets()
    {
        var usuario = new Usuario();
        Assert.IsNotNull(usuario.Tickets);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaListaPuntos()
    {
        var usuario = new Usuario();
        Assert.IsNotNull(usuario.HistorialPuntuacion);
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaNombreObligatorioVacio()
    {
        var usuario = new Usuario();
        Assert.IsTrue(string.IsNullOrEmpty(usuario.Nombre));
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaApellidoObligatorioVacio()
    {
        var usuario = new Usuario();
        Assert.IsTrue(string.IsNullOrEmpty(usuario.Apellido));
    }

    [TestMethod]
    public void ConstructorSinParametros_InicializaEmailObligatorioVacio()
    {
        var usuario = new Usuario();
        Assert.IsTrue(string.IsNullOrEmpty(usuario.Email));
    }
}
