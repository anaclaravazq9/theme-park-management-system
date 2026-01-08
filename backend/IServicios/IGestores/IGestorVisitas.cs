using Dominio;

namespace IServicios.IGestores;

public interface IGestorVisitas
{
    public Visita RegistrarIngreso(string tipoIdentificador, Guid identificador, int idAtraccion);
    public Visita RegistrarEgreso(string tipoIdentificador, Guid identificador, int idAtraccion);
    public List<(int IdAtraccion, string NombreAtraccion, int CantidadVisitas)> GenerarReporteUsoAtracciones(DateTime? fechaInicio, DateTime? fechaFin);
}
