using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionVisita
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Visita>().Property(v => v.FechaYHoraIngreso)
            .IsRequired();

        modelBuilder.Entity<Visita>().Property(v => v.FueDuranteEventoEspecial)
            .IsRequired();

        modelBuilder.Entity<Visita>()
            .HasOne(v => v.Visitante)
            .WithMany()
            .HasForeignKey("UsuarioId")
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Visita>()
            .HasOne(v => v.AtraccionVisitada)
            .WithMany()
            .HasForeignKey("AtraccionId")
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Visita>()
            .HasOne(v => v.Ticket)
            .WithMany()
            .HasForeignKey("TicketId")
            .OnDelete(DeleteBehavior.ClientSetNull);
    }
}
