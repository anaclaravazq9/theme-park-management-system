using Excepciones;

namespace Dominio;

public class Incidencia
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public DateTime Fecha { get; set; }

    public DateTime? FechaFin { get; set; }

    public Incidencia()
    {
        // Constructor para EFCore
        Nombre = string.Empty;
        Descripcion = string.Empty;
    }

    public Incidencia(string nombre, string descripcion, DateTime fecha, DateTime? fechaFin)
    {
        ValidarAtributos(nombre, descripcion, fecha, fechaFin);
        Nombre = nombre;
        Descripcion = descripcion;
        Fecha = fecha;
        FechaFin = fechaFin;
    }

    public bool EsTemporal()
    {
        return FechaFin.HasValue;
    }

    public bool TemporalEstaActivaEnRango(DateTime inicio, DateTime fin)
    {
        if(!EsTemporal())
        {
            return false;
        }

        return Fecha < fin && FechaFin!.Value > inicio;
    }

    public bool EstaActivaEn(DateTime fecha)
    {
        if(!EsTemporal())
        {
            return true;
        }

        return fecha >= Fecha && fecha <= FechaFin.Value;
    }

    private void ValidarAtributos(string nombre, string descripcion, DateTime fecha, DateTime? fechaFin)
    {
        ValidarNoVacio(nombre, "nombre");
        ValidarNoVacio(descripcion, "descripción");
        ValidarFechaNoDefault(fecha);
        ValidarFechaFinMayorAFechaInicio(fecha, fechaFin);
    }

    private void ValidarNoVacio(string valor, string nombreCampo)
    {
        if(string.IsNullOrWhiteSpace(valor))
        {
            throw new ExcepcionDeArgumento($"El campo {nombreCampo} no puede ser vacío.");
        }
    }

    private void ValidarFechaNoDefault(DateTime fecha)
    {
        if(fecha == default)
        {
            throw new ExcepcionDeArgumento("La fecha no puede ser la fecha por defecto.");
        }
    }

    private void ValidarFechaFinMayorAFechaInicio(DateTime fechaInicio, DateTime? fechaFin)
    {
        if(fechaFin.HasValue && fechaFin.Value <= fechaInicio)
        {
            throw new ExcepcionDeArgumento("La fecha fin no puede ser menor a la fecha de inicio.");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj is Incidencia incidencia)
        {
            return Id == incidencia.Id;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
