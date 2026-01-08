using Excepciones;

namespace Dominio;

public abstract class Ticket
{
    public int Id { get; set; }
    public Guid QR { get; set; }
    public DateTime Fecha { get; set; }

    public abstract bool EsValido(int idAtraccion, DateTime fecha);
    protected void ValidarFechaNoDefault(DateTime fecha)
    {
        if(fecha == default)
        {
            throw new ExcepcionDeArgumento("La fecha no puede ser el valor por defecto.");
        }
    }
}
