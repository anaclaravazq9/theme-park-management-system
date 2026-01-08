using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionEventoEspecial
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventoEspecial>().Property(e => e.Nombre)
            .IsRequired();

        modelBuilder.Entity<EventoEspecial>().Property(e => e.FechaYHoraInicio)
            .IsRequired();

        modelBuilder.Entity<EventoEspecial>().Property(e => e.FechaYHoraFin)
            .IsRequired();

        modelBuilder.Entity<EventoEspecial>()
            .HasMany(e => e.AtraccionesIncluidas)
            .WithMany();
    }
}
