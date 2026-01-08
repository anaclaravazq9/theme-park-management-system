using Dominio.Enums;
using Excepciones;

namespace Dominio;

public class Atraccion
{
    public const int _limiteCapacidad = 10000;
    public const int _maximoCaracteresDescripcion = 500;
    public int Id { get; set; }
    public string Nombre { get; set; }
    public TipoDeAtraccion TipoDeAtraccion { get; set; }
    public int EdadMinima { get; set; }
    public int CapacidadMaxima { get; set; }
    public int CapacidadLibre { get; set; }
    public string Descripcion { get; set; }
    public virtual ICollection<Incidencia> IncidenciasActivas { get; } = [];

    public Atraccion()
    {
        // Constructor para EF
        Nombre = string.Empty;
        TipoDeAtraccion = 0;
        Descripcion = string.Empty;
    }

    public Atraccion(string nombre, TipoDeAtraccion tipoDeAtraccion, int edadMinima, int capacidadMaxima,
        string descripcion)
    {
        ValidarAtributos(nombre, tipoDeAtraccion, edadMinima, capacidadMaxima, descripcion);
        Nombre = nombre;
        TipoDeAtraccion = tipoDeAtraccion;
        EdadMinima = edadMinima;
        CapacidadMaxima = capacidadMaxima;
        Descripcion = descripcion;
        CapacidadLibre = capacidadMaxima;
    }

    public void Actualizar(Atraccion atraccionActualizada)
    {
        ValidarAtributos(atraccionActualizada.Nombre, atraccionActualizada.TipoDeAtraccion, atraccionActualizada.EdadMinima, atraccionActualizada.CapacidadMaxima, atraccionActualizada.Descripcion);
        Nombre = atraccionActualizada.Nombre;
        TipoDeAtraccion = atraccionActualizada.TipoDeAtraccion;
        EdadMinima = atraccionActualizada.EdadMinima;
        CapacidadMaxima = atraccionActualizada.CapacidadMaxima;
        Descripcion = atraccionActualizada.Descripcion;
    }

    public bool TieneCupo()
    {
        return CapacidadLibre > 0;
    }

    public void OcuparCupo()
    {
        ValidarHayCuposDisponibles();
        CapacidadLibre--;
    }

    public void LiberarCupo()
    {
        ValidarCapacidadLibreNoExcedeCapacidadMaxima();
        CapacidadLibre++;
    }

    public void AgregarIncidenciaActiva(Incidencia incidencia)
    {
        ValidarIncidenciaNoNula(incidencia);
        IncidenciasActivas.Add(incidencia);
    }

    public void EliminarIncidenciaActiva(Incidencia incidencia)
    {
        ValidarIncidenciaNoNula(incidencia);
        ValidarIncidenciaEnIncidenciasActivas(incidencia);
        IncidenciasActivas.Remove(incidencia);
    }

    private void ValidarAtributos(string nombre, TipoDeAtraccion tipoDeAtraccion, int edadMinima,
        int capacidadMaxima, string descripcion)
    {
        ValidarNombre(nombre);
        ValidarTipoDeAtraccion(tipoDeAtraccion);
        ValidarEdadMinima(edadMinima);
        ValidarCapacidadMaxima(capacidadMaxima);
        ValidarDescripcion(descripcion);
    }

    private void ValidarNombre(string nombre)
    {
        if(string.IsNullOrWhiteSpace(nombre))
        {
            throw new ExcepcionDeArgumento("El nombre no puede estar vacío.");
        }
    }

    private void ValidarTipoDeAtraccion(TipoDeAtraccion tipoDeAtraccion)
    {
        if(!Enum.IsDefined(typeof(TipoDeAtraccion), tipoDeAtraccion))
        {
            throw new ExcepcionDeArgumento("El tipo de atracción no es válido.");
        }
    }

    private void ValidarEdadMinima(int edadMinima)
    {
        if(edadMinima < 0)
        {
            throw new ExcepcionDeArgumento("La edad mínima no puede ser negativa.");
        }
    }

    private void ValidarCapacidadMaxima(int capacidadMaxima)
    {
        if(capacidadMaxima <= 0)
        {
            throw new ExcepcionDeArgumento("La capacidad máxima no puede ser negativa o nula.");
        }

        if(capacidadMaxima > _limiteCapacidad)
        {
            throw new ExcepcionDeArgumento($"La capacidad máxima no puede ser mayor a {_limiteCapacidad}.");
        }
    }

    private void ValidarDescripcion(string descripcion)
    {
        if(descripcion.Length > _maximoCaracteresDescripcion)
        {
            throw new ExcepcionDeArgumento("La descripción no puede tener más de " +
                                           $"{_maximoCaracteresDescripcion} caracteres.");
        }
    }

    private void ValidarHayCuposDisponibles()
    {
        if(CapacidadLibre <= 0)
        {
            throw new ExcepcionDeNegocio("No hay cupo disponible en la atracción.");
        }
    }

    private void ValidarCapacidadLibreNoExcedeCapacidadMaxima()
    {
        if(CapacidadLibre >= CapacidadMaxima)
        {
            throw new ExcepcionDeNegocio("La capacidad libre ya está al máximo.");
        }
    }

    private void ValidarIncidenciaNoNula(Incidencia incidencia)
    {
        if(incidencia == null)
        {
            throw new ExcepcionDeArgumento("La incidencia no puede ser nula");
        }
    }

    private void ValidarIncidenciaEnIncidenciasActivas(Incidencia incidencia)
    {
        if(!IncidenciasActivas.Contains(incidencia))
        {
            throw new ExcepcionDeNegocio("La incidencia no existe en la lista de incidencias activas.");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj is not Atraccion otraAtraccion)
        {
            return false;
        }

        return Id == otraAtraccion.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
