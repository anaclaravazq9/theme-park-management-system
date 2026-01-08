using Excepciones;

namespace Dominio;

public class EventoEspecial
{
    public const int _duracionPorDefecto = 4; // en horas
    public int Id { get; set; }
    public string Nombre { get; set; }
    public DateTime FechaYHoraInicio { get; set; }
    public DateTime FechaYHoraFin { get; set; }
    public int Aforo { get; set; }
    public int CuposDisponibles { get; set; }
    public int CostoAdicional { get; set; }
    public virtual ICollection<Atraccion> AtraccionesIncluidas { get; set; }

    public EventoEspecial()
    {
        // Constructor para EFCore
        Nombre = string.Empty;
        AtraccionesIncluidas = [];
    }

    public EventoEspecial(string nombre, DateTime fechaYHoraInicio, int aforo, int costoAdicional)
    {
        ValidarAtributos(nombre, fechaYHoraInicio, aforo, costoAdicional);

        Nombre = nombre;
        FechaYHoraInicio = fechaYHoraInicio;
        FechaYHoraFin = FechaYHoraInicio.AddHours(_duracionPorDefecto);
        Aforo = aforo;
        CuposDisponibles = aforo;
        CostoAdicional = costoAdicional;
        AtraccionesIncluidas = [];
    }

    public void OcuparCupo()
    {
        ValidarHayCuposDisponibles();

        CuposDisponibles--;
    }

    public bool EstaEnCursoEn(DateTime fecha)
    {
        return fecha >= FechaYHoraInicio && fecha <= FechaYHoraFin;
    }

    public void AgregarAtraccionesIncluidas(IEnumerable<Atraccion> atracciones)
    {
        if(atracciones == null)
        {
            throw new ExcepcionDeArgumento("La lista de atracciones no puede ser nula");
        }

        AtraccionesIncluidas = atracciones.ToList();
    }

    public bool ContieneAtraccion(int idAtraccion)
    {
        return AtraccionesIncluidas.Any(a => a.Id == idAtraccion);
    }

    private void ValidarAtributos(string nombre, DateTime fechaYHoraInicio, int aforo, int costoAdicional)
    {
        ValidarNombre(nombre);
        ValidarFechaYHoraInicio(fechaYHoraInicio);
        ValidarAforo(aforo);
        ValidarCostoAdicional(costoAdicional);
    }

    private void ValidarNombre(string nombre)
    {
        if(string.IsNullOrEmpty(nombre))
        {
            throw new ExcepcionDeArgumento("El nombre no puede ser nulo o vacío");
        }
    }

    private void ValidarFechaYHoraInicio(DateTime fechaYHoraInicio)
    {
        if(fechaYHoraInicio == default)
        {
            throw new ExcepcionDeArgumento("La fecha y hora de inicio no puede ser la default");
        }
    }

    private void ValidarAforo(int aforo)
    {
        if(aforo <= 0)
        {
            throw new ExcepcionDeArgumento("El aforo debe ser mayor que 0");
        }
    }

    private void ValidarCostoAdicional(int costoAdicional)
    {
        if(costoAdicional < 0)
        {
            throw new ExcepcionDeArgumento("El costo debe ser mayor o igual que 0");
        }
    }

    private void ValidarHayCuposDisponibles()
    {
        if(CuposDisponibles == 0)
        {
            throw new ExcepcionDeNegocio("No hay cupos disponibles");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj is not EventoEspecial otroEventoEspecial)
        {
            return false;
        }

        return Id == otroEventoEspecial.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
