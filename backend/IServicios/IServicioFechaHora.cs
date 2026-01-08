namespace IServicios;

public interface IServicioFechaHora
{
    public DateTime ObtenerFechaActual();
    public DateTime ConfigurarFechaHora(string fechaIngresada);
}
