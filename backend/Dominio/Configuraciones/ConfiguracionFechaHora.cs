using Excepciones;

namespace Dominio.Configuraciones;

public class ConfiguracionFechaHora
{
    public int Id { get; set; } // Para EFCore

    public DateTime? FechaConfigurada { get; private set; }
    public ConfiguracionFechaHora()
    {
        FechaConfigurada = null;
    }

    public DateTime FechaYHoraActual()
    {
        return FechaConfigurada ?? DateTime.Now;
    }

    public void Configurar(DateTime nuevaFecha)
    {
        ValidarFechaMayorAFechaActual(nuevaFecha);

        FechaConfigurada = nuevaFecha;
    }

    private void ValidarFechaMayorAFechaActual(DateTime fecha)
    {
        if(fecha < FechaYHoraActual())
        {
            throw new ExcepcionDeNegocio("No se puede configurar una fecha menor a la actual");
        }
    }
}
