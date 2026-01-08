using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionSesion
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sesion>().Property(s => s.UsuarioId)
            .IsRequired();

        modelBuilder.Entity<Sesion>().Property(s => s.Token)
            .IsRequired();

        modelBuilder.Entity<Sesion>().HasIndex(s => s.Token)
            .IsUnique();
    }
}
