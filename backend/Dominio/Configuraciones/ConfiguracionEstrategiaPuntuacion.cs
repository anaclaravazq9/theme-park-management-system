using Excepciones;

namespace Dominio.Configuraciones;

public class ConfiguracionEstrategiaPuntuacion(DateTime fechaYHoraActual)
{
    public int Id { get; set; } // Para EFCore
    public string NombreEstrategiaActiva { get; private set; } = "Atracción";
    public DateTime FechaYHoraUltimoCambio { get; private set; } = fechaYHoraActual;

    public ConfiguracionEstrategiaPuntuacion()
        : this(default)
    {
        // Constructor para EFCore
    }

    public void CambiarConfiguracionEstrategia(string nombre, DateTime fechaCambio)
    {
        ValidarNombreDistinto(nombre);
        ValidarFechaPosterior(fechaCambio);
        NombreEstrategiaActiva = nombre;
        FechaYHoraUltimoCambio = fechaCambio;
    }

    private void ValidarNombreDistinto(string nombre)
    {
        if(nombre == NombreEstrategiaActiva)
        {
            throw new ExcepcionDeNegocio("La estrategia que se desea activar ya se encuentra activa.");
        }
    }

    private void ValidarFechaPosterior(DateTime fechaCambio)
    {
        if(fechaCambio < FechaYHoraUltimoCambio)
        {
            throw new ExcepcionDeNegocio("La fecha y hora del cambio no puede ser anterior a la del último cambio.");
        }
    }
}
