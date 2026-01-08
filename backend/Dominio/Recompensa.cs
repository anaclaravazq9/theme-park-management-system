using Dominio.Enums;
using Excepciones;

namespace Dominio;

public class Recompensa
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public int CostoPuntos { get; set; }
    public int CantidadDisponible { get; set; }
    public NivelMembresia? NivelMembresiaRequerido { get; set; }

    public Recompensa()
    {
        // Constructor para EFCore
        Nombre = string.Empty;
        Descripcion = string.Empty;
    }

    public Recompensa(string nombre, string descripcion, int costoPuntos, int cantidadDisponible, NivelMembresia? nivelMembresiaRequerido)
    {
        ValidarAtributos(nombre, descripcion, costoPuntos, cantidadDisponible);
        Nombre = nombre;
        Descripcion = descripcion;
        CostoPuntos = costoPuntos;
        CantidadDisponible = cantidadDisponible;
        NivelMembresiaRequerido = nivelMembresiaRequerido;
    }

    public void DecrementarCantidadDisponible()
    {
        if(CantidadDisponible <= 0)
        {
            throw new ExcepcionDeNegocio("No hay recompensas disponibles para canjear.");
        }

        CantidadDisponible--;
    }

    private void ValidarAtributos(string nombre, string descripcion, int costoPuntos, int cantidadDisponible)
    {
        ValidarNombre(nombre);
        ValidarDescripcion(descripcion);
        ValidarCostoNoMenorACero(costoPuntos);
        ValidarCantidadDisponibleNoMenorACero(cantidadDisponible);
    }

    private void ValidarCostoNoMenorACero(int valor)
    {
        if(valor <= 0)
        {
            throw new ExcepcionDeArgumento("El costo en puntos no puede ser menor o igual a cero.");
        }
    }

    private void ValidarCantidadDisponibleNoMenorACero(int valor)
    {
        if(valor <= 0)
        {
            throw new ExcepcionDeNegocio("La cantidad disponible no puede ser menor o igual a cero.");
        }
    }

    private void ValidarNombre(string nombre)
    {
        if(string.IsNullOrWhiteSpace(nombre))
        {
            throw new ExcepcionDeArgumento("El nombre no puede estar vacío.");
        }
    }

    private void ValidarDescripcion(string descripcion)
    {
        if(string.IsNullOrWhiteSpace(descripcion))
        {
            throw new ExcepcionDeArgumento("La descripción no puede estar vacía.");
        }
    }
}
