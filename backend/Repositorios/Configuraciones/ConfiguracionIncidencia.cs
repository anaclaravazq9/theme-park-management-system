using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionIncidencia
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Incidencia>().Property(i => i.Nombre)
            .IsRequired();

        modelBuilder.Entity<Incidencia>().Property(i => i.Descripcion)
            .IsRequired();

        modelBuilder.Entity<Incidencia>().Property(i => i.Fecha)
            .IsRequired();
        modelBuilder.Entity<Incidencia>().Property(i => i.FechaFin)
            .IsRequired(false);
    }
}
