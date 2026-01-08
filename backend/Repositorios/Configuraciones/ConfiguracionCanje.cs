using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionCanje
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Canje>().Property(c => c.FechaCanje).IsRequired();

        modelBuilder.Entity<Canje>()
            .HasOne(c => c.Visitante)
            .WithMany()
            .HasForeignKey("UsuarioId")
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Canje>()
            .HasOne(c => c.Recompensa)
            .WithMany()
            .HasForeignKey("RecompensaId")
            .OnDelete(DeleteBehavior.ClientSetNull);
    }
}
