using Dominio;
using Dominio.Configuraciones;
using Microsoft.EntityFrameworkCore;
using Repositorios.Configuraciones;

namespace Repositorios.Contexto;

public class ParqueContext(DbContextOptions<ParqueContext> opciones) : DbContext(opciones)
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<EventoEspecial> Eventos { get; set; }
    public DbSet<Visita> Visitas { get; set; }
    public DbSet<Atraccion> Atracciones { get; set; }
    public DbSet<MantenimientoPreventivo> MantenimientosPreventivos { get; set; }
    public DbSet<Sesion> Sesiones { get; set; }
    public DbSet<ConfiguracionFechaHora> ConfiguracionesFechaHora { get; set; }
    public DbSet<ConfiguracionEstrategiaPuntuacion> ConfiguracionesEstrategiasPuntuacion { get; set; }
    public DbSet<Recompensa> Recompensas { get; set; }
    public DbSet<Canje> Canjes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfiguracionUsuario.Configurar(modelBuilder);
        ConfiguracionTicket.Configurar(modelBuilder);
        ConfiguracionAtraccion.Configurar(modelBuilder);
        ConfiguracionIncidencia.Configurar(modelBuilder);
        ConfiguracionEventoEspecial.Configurar(modelBuilder);
        ConfiguracionVisita.Configurar(modelBuilder);
        ConfiguracionesSistema.Configurar(modelBuilder);
        ConfiguracionSesion.Configurar(modelBuilder);
        ConfiguracionRecompensa.Configurar(modelBuilder);
        ConfiguracionCanje.Configurar(modelBuilder);
        ConfiguracionMantenimientoPreventivo.Configurar(modelBuilder);
    }
}
