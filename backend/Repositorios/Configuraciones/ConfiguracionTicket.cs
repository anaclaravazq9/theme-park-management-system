using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios.Configuraciones;

public static class ConfiguracionTicket
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>()
            .Property<int>("UsuarioId");

        // TPH para Ticket. Diferenciar general y especial
        modelBuilder.Entity<Ticket>()
            .HasDiscriminator<string>("TipoTicket")
            .HasValue<TicketGeneral>("General")
            .HasValue<TicketEspecial>("Especial");

        // ticket especial tiene evento
        modelBuilder.Entity<TicketEspecial>()
            .HasOne(t => t.EventoEspecial).WithMany()
            .HasForeignKey("EventoId")
            .IsRequired();
    }
}
