using System.Text.RegularExpressions;
using Dominio.Enums;
using Dominio.Puntuaciones;
using Excepciones;
using Utilidades;

namespace Dominio;

public class Usuario
{
    private const int _maximoCaracteres = 100;

    private string _contrasenaEncriptada;
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }

    public string ContrasenaEncriptada
    {
        // Propiedad expuesta solo para el mapeo con EF, sin perder protección de la contraseña.
        set => _contrasenaEncriptada = value;
    }

    public virtual ICollection<TipoRol> Roles { get; set; } = [];
    public DateTime? FechaNacimiento { get; private set; }
    public NivelMembresia? Membresia { get; private set; }
    public Guid? Pulsera { get; set; }
    public virtual ICollection<Ticket> Tickets { get; } = new List<Ticket>()!;
    public virtual ICollection<RegistroPuntuacion> HistorialPuntuacion { get; } = [];

    public Usuario()
    {
        // Constructor para EF
        _contrasenaEncriptada = string.Empty;
        Nombre = string.Empty;
        Apellido = string.Empty;
        Email = string.Empty;
    }

    public Usuario(string nombre, string apellido, string email, string contrasena, List<TipoRol> roles, DateTime? fechaNacimiento = null, NivelMembresia? membresia = null)
    {
        ValidarAtributos(nombre, apellido, email);
        ValidarContrasena(contrasena);
        ValidarRoles(roles);

        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        _contrasenaEncriptada = UtilidadEncriptacion.Encriptar(contrasena);
        Roles = roles;

        ValidarMembresia(membresia);
        AsignarAtributosVisitante(fechaNacimiento, membresia);
    }

    public static Usuario CrearVisitante(string nombre, string apellido, string email, string contrasena, DateTime fechaNacimiento)
    {
        var rol = new List<TipoRol> { TipoRol.Visitante };
        return new Usuario(nombre, apellido, email, contrasena, rol, fechaNacimiento, NivelMembresia.Estandar);
    }

    public static Usuario CrearParaActualizar(string nombre, string apellido, string email, DateTime? fechaNacimiento = null)
    { // Crea un usuario temporal para actualizar datos. Contiene datos actualizables y no se realizan validaciones.
        return new Usuario
        {
            Nombre = nombre,
            Apellido = apellido,
            Email = email,
            FechaNacimiento = fechaNacimiento
        };
    }

    public void Actualizar(Usuario usuarioActualizado, string contrasena) // Solo se consideran cambios en datos actualizables según requerimientos (se asume que usuarioActualizado siempre es creado por Usuario.CrearParaActualizar).
    {
        ValidarIdentidad(usuarioActualizado);

        ValidarAtributos(usuarioActualizado.Nombre, usuarioActualizado.Apellido, usuarioActualizado.Email);

        Nombre = usuarioActualizado.Nombre;
        Apellido = usuarioActualizado.Apellido;
        Email = usuarioActualizado.Email;

        if(!string.IsNullOrWhiteSpace(contrasena))
        {
            ValidarContrasena(contrasena);
            _contrasenaEncriptada = UtilidadEncriptacion.Encriptar(contrasena);
        }

        AsignarAtributosVisitante(usuarioActualizado.FechaNacimiento, Membresia);
    }

    public bool Autenticar(string contrasenaIngresada)
    {
        return UtilidadEncriptacion.Autenticar(contrasenaIngresada, _contrasenaEncriptada);
    }

    public void AgregarTicket(Ticket ticket)
    {
        ValidarTicketNoNulo(ticket);
        ValidarPuedeTenerTickets();
        Tickets.Add(ticket);
    }

    public void EliminarTicket(Ticket ticket)
    {
        ValidarTicketNoNulo(ticket);
        ValidarPuedeTenerTickets();
        Tickets.Remove(ticket);
    }

    public Ticket ObtenerTicketValido(int idAtraccion, DateTime fecha)
    {
        ValidarTieneTicketValido(idAtraccion, fecha);
        return Tickets.First(t => t.EsValido(idAtraccion, fecha));
    }

    public bool TieneTicket(Guid codigoTicket)
    {
        ValidarPuedeTenerTickets();
        return Tickets.Any(t => t.QR == codigoTicket);
    }

    public Ticket ObtenerTicketPorQr(Guid qr)
    {
        Ticket ticket = Tickets.FirstOrDefault(t => t.QR == qr);
        if(ticket == null)
        {
            throw new ExcepcionNoEncontrado("Ticket no encontrado.");
        }

        return ticket;
    }

    public void AgregarRegistroPuntuacion(DateTime fechaHora, int puntos, string origen, string tipoEstrategiaActiva)
    {
        var registro = new RegistroPuntuacion(fechaHora, puntos, origen, tipoEstrategiaActiva);
        HistorialPuntuacion.Add(registro);
    }

    public int ObtenerPuntos()
    {
        var puntos = HistorialPuntuacion.Sum(r => r.Puntos);
        return puntos;
    }

    public int ObtenerPuntosGanadosPorDia(DateTime dia)
    {
        return HistorialPuntuacion
            .Where(r => r.Fecha.Date == dia.Date && r.Puntos >= 0)
            .Sum(r => r.Puntos);
    }

    public bool TieneRol(TipoRol tipo)
    {
        return Roles.Any(r => r == tipo);
    }

    public bool SuperaEdadMinima(int edadMinima, DateTime fechaActual)
    {
        ValidarTieneFechaNacimiento();
        var edad = fechaActual.Year - FechaNacimiento.Value.Year;

        if(FechaNacimiento.Value.Date > fechaActual.AddYears(-edad))
        {
            edad--;
        }

        return edad >= edadMinima;
    }

    private bool EsVisitante()
    {
        return TieneRol(TipoRol.Visitante);
    }

    private void AsignarAtributosVisitante(DateTime? fechaNacimiento, NivelMembresia? membresia)
    {
        if(EsVisitante())
        {
            ValidarFechaNacimientoNoNula(fechaNacimiento);
            ValidarMembresiaNoNula(membresia);

            FechaNacimiento = fechaNacimiento;
            Membresia = membresia;

            if(Pulsera == null)
            {
                Pulsera = Guid.NewGuid();
            }
        }
        else if(fechaNacimiento != null || membresia != null)
        {
            throw new ExcepcionDeNegocio("Solo los usuarios con rol Visitante pueden tener fecha de nacimiento y membresía.");
        }
    }

    private void ValidarTieneTicketValido(int idAtraccion, DateTime fecha)
    {
        ValidarPuedeTenerTickets();
        if(!Tickets.Any(t => t.EsValido(idAtraccion, fecha)))
        {
            throw new ExcepcionDeNegocio("El usuario no posee un ticket válido para la atracción en la fecha indicada.");
        }
    }

    private void ValidarPuedeTenerTickets()
    {
        if(!EsVisitante())
        {
            throw new ExcepcionDeNegocio("Solo los usuarios con rol Visitante pueden tener tickets.");
        }
    }

    private void ValidarTieneFechaNacimiento()
    {
        if(!EsVisitante())
        {
            throw new ExcepcionDeNegocio("Solo los usuarios con rol Visitante tienen fecha de nacimiento.");
        }
    }

    private void ValidarAtributos(string nombre, string apellido, string email)
    {
        ValidarNoVacio(nombre, "nombre");
        ValidarNoVacio(apellido, "apellido");
        ValidarNoVacio(email, "email");

        ValidarLargo(nombre, "nombre");
        ValidarLargo(apellido, "apellido");
        ValidarLargo(email, "email");

        ValidarFormatoEmail(email);
    }

    private void ValidarContrasena(string contrasena)
    {
        ValidarNoVacio(contrasena, "contraseña");
        ValidarLargo(contrasena, "contraseña");
    }

    private void ValidarFormatoEmail(string email)
    {
        if(!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
        {
            // Valida formato de email con arroba y dominio (ej: usuario@dominio.com)
            throw new ExcepcionDeArgumento("El formato del email es inválido.");
        }
    }

    private void ValidarLargo(string valor, string nombreCampo)
    {
        if(valor.Length > _maximoCaracteres)
        {
            throw new ExcepcionDeArgumento($"El campo {nombreCampo} no puede tener más de {_maximoCaracteres} caracteres.");
        }
    }

    private void ValidarNoVacio(string valor, string nombreCampo)
    {
        if(string.IsNullOrWhiteSpace(valor))
        {
            throw new ExcepcionDeArgumento($"El campo {nombreCampo} no puede ser vacío.");
        }
    }

    private void ValidarFechaNacimientoNoNula(DateTime? fechaNacimiento)
    {
        if(fechaNacimiento == null)
        {
            throw new ExcepcionDeArgumento("La fecha de nacimiento no puede ser nula para un usuario con rol Visitante");
        }
    }

    private void ValidarMembresiaNoNula(NivelMembresia? membresia)
    {
        if(membresia == null)
        {
            throw new ExcepcionDeArgumento("La membresía no puede ser nula para un usuario con rol Visitante");
        }
    }

    private void ValidarRoles(List<TipoRol> roles)
    {
        if(roles == null || roles.Count == 0)
        {
            throw new ExcepcionDeArgumento("El usuario debe tener al menos un rol asignado.");
        }

        foreach(var rol in roles)
        {
            if(!Enum.IsDefined(typeof(TipoRol), rol))
            {
                throw new ExcepcionDeArgumento($"Rol inválido");
            }
        }
    }

    private void ValidarMembresia(NivelMembresia? membresia)
    {
        if(membresia.HasValue && !Enum.IsDefined(typeof(NivelMembresia), membresia))
        {
            throw new ExcepcionDeArgumento("Nivel de membresía inválido.");
        }
    }

    private void ValidarTicketNoNulo(Ticket ticket)
    {
        if(ticket == null)
        {
            throw new ExcepcionDeArgumento("El ticket no puede ser nulo.");
        }
    }

    private void ValidarIdentidad(Usuario otroUsuario)
    {
        if(!Equals(otroUsuario))
        {
            throw new ExcepcionDeNegocio("No se puede actualizar un usuario con otro diferente.");
        }
    }

    public override bool Equals(object? otro)
    {
        var otroUsuario = otro as Usuario;
        return otroUsuario != null && Id == otroUsuario.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
