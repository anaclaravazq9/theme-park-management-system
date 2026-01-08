using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public class ConfiguracionRecompensa
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Recompensa>();
        e.Property(r => r.Nombre).IsRequired();
        e.Property(r => r.Descripcion).IsRequired();
        e.Property(r => r.CostoPuntos).IsRequired();
        e.Property(r => r.CantidadDisponible).IsRequired();
    }
}
