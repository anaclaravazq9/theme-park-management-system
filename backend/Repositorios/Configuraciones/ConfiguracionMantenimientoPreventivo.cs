using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionMantenimientoPreventivo
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MantenimientoPreventivo>().Property(m => m.FechaInicio)
            .IsRequired();
        modelBuilder.Entity<MantenimientoPreventivo>().Property(m => m.Duracion)
            .IsRequired();
        modelBuilder.Entity<MantenimientoPreventivo>().Property(m => m.Descripcion)
            .IsRequired();
    }
}
