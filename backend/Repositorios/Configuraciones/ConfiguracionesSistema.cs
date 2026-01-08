using Dominio.Configuraciones;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionesSistema
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        // ConfiguracionEstrategiaPuntuacion
        modelBuilder.Entity<ConfiguracionEstrategiaPuntuacion>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.NombreEstrategiaActiva).IsRequired();
            b.Property(c => c.FechaYHoraUltimoCambio).IsRequired();
        });

        // ConfiguracionFechaHora
        modelBuilder.Entity<ConfiguracionFechaHora>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.FechaConfigurada);
        });
    }
}
