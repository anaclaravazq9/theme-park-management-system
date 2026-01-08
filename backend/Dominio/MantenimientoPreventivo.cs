using Excepciones;

namespace Dominio;

public class MantenimientoPreventivo
{
    public int Id { get; set; }
    public string Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public int Duracion { get; set; } // en horas
    public MantenimientoPreventivo()
    {
        // Constructor para EFCore
        Descripcion = string.Empty;
    }

    public MantenimientoPreventivo(DateTime fecha, int duracion, string descripcion)
    {
        ValidarAtributos(fecha, duracion, descripcion);

        FechaInicio = fecha;
        Duracion = duracion;
        Descripcion = descripcion;
    }

    public bool EstaEnCurso(DateTime fechaActual)
    {
        var resultado = fechaActual >= FechaInicio && fechaActual <= FechaInicio.AddHours(Duracion);
        return resultado;
    }

    public DateTime ObtenerFechaFin()
    {
        return FechaInicio.AddHours(Duracion);
    }

    private void ValidarAtributos(DateTime fecha, int duracion, string descripcion)
    {
        ValidarFechaNoDefault(fecha);
        ValidarDuracionMayorACero(duracion);
        ValidarDescripcionNoVacia(descripcion);
    }

    private void ValidarDuracionMayorACero(int duracion)
    {
        if(duracion <= 0)
        {
            throw new ExcepcionDeArgumento("La duración debe ser mayor que cero.");
        }
    }

    private void ValidarDescripcionNoVacia(string descripcion)
    {
        if(string.IsNullOrWhiteSpace(descripcion))
        {
            throw new ExcepcionDeArgumento("La descripción no puede ser nula o vacía.");
        }
    }

    private void ValidarFechaNoDefault(DateTime fecha)
    {
        if(fecha == default)
        {
            throw new ExcepcionDeArgumento("La fecha no puede ser la por defecto.");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj is not MantenimientoPreventivo otroMantenimientoPreventivo)
        {
            return false;
        }

        return Id == otroMantenimientoPreventivo.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
