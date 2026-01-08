using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionAtraccion
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Atraccion>().Property(a => a.Nombre)
            .IsRequired();

        modelBuilder.Entity<Atraccion>().HasIndex(a => a.Nombre)
            .IsUnique();

        modelBuilder.Entity<Atraccion>().Property(a => a.Descripcion)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<Atraccion>()
            .HasMany(a => a.IncidenciasActivas)
            .WithOne()
            .HasForeignKey("AtraccionId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
