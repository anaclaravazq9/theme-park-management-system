using Excepciones;

namespace Dominio.Puntuaciones;

public class RegistroPuntuacion
{
    public DateTime Fecha { get; private set; }
    public int Puntos { get; private set; } = 0;
    public string Origen { get; private set; }
    public string EstrategiaActiva { get; private set; }
    public RegistroPuntuacion()
    {
        Fecha = DateTime.MinValue;
        Puntos = 0;
        Origen = string.Empty;
        EstrategiaActiva = string.Empty;

        // Constructor para EFCore
    }

    public RegistroPuntuacion(DateTime fecha, int puntos, string origen, string estrategiaActiva)
    {
        ValidarOrigenNoVacio(origen);
        ValidarEstrategiaNoVacia(estrategiaActiva);
        ValidarFechaNoDefault(fecha);
        Fecha = fecha;
        Puntos = puntos;
        Origen = origen;
        EstrategiaActiva = estrategiaActiva;
    }

    private void ValidarFechaNoDefault(DateTime fecha)
    {
        if(fecha == default)
        {
            throw new ExcepcionDeArgumento("El registro debe tener una fecha válida.");
        }
    }

    private void ValidarOrigenNoVacio(string origen)
    {
        if(string.IsNullOrWhiteSpace(origen))
        {
            throw new ExcepcionDeArgumento("El registro debe tener un origen válido.");
        }
    }

    private void ValidarEstrategiaNoVacia(string estrategiaActiva)
    {
        if(string.IsNullOrWhiteSpace(estrategiaActiva))
        {
            throw new ExcepcionDeArgumento("El registro debe tener una estrategia activa");
        }
    }
}
