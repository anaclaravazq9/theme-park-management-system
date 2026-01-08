using System.Diagnostics.CodeAnalysis;
using Dominio;
using Dominio.Configuraciones;
using IRepositorios;
using IServicios;
using IServicios.IGestores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositorios;
using Repositorios.Contexto;
using Servicios;
using Servicios.Gestores;

namespace ServiciosFactory;

public static class InyeccionDependencias
{
    [ExcludeFromCodeCoverage]
    public static void AddServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IRepositorio<Atraccion>, RepositorioAtracciones>();
        serviceCollection.AddScoped<IRepositorio<EventoEspecial>, RepositorioEventosEspeciales>();
        serviceCollection.AddScoped<IRepositorio<Usuario>, RepositorioUsuarios>();
        serviceCollection.AddScoped<IRepositorio<Visita>, RepositorioVisitas>();
        serviceCollection.AddScoped<IRepositorio<Sesion>, Repositorio<Sesion>>();
        serviceCollection.AddScoped<IRepositorio<Recompensa>, Repositorio<Recompensa>>();
        serviceCollection.AddScoped<IRepositorio<Canje>, RepositorioCanjes>();
        serviceCollection.AddScoped<IRepositorio<MantenimientoPreventivo>, Repositorio<MantenimientoPreventivo>>();
        serviceCollection.AddScoped<IRepositorio<ConfiguracionEstrategiaPuntuacion>, Repositorio<ConfiguracionEstrategiaPuntuacion>>();
        serviceCollection.AddScoped<IRepositorio<ConfiguracionFechaHora>, Repositorio<ConfiguracionFechaHora>>();
        serviceCollection.AddScoped<IServicioFechaHora, ServicioFechaHora>();
        serviceCollection.AddScoped<IServicioPuntuacion, ServicioPuntuacion>();
        serviceCollection.AddScoped<IGestorSesiones, GestorSesiones>();
        serviceCollection.AddScoped<IGestorVisitas, GestorVisitas>();
        serviceCollection.AddScoped<IGestorAtracciones, GestorAtracciones>();
        serviceCollection.AddScoped<IGestorEventosEspeciales, GestorEventosEspeciales>();
        serviceCollection.AddScoped<IGestorTickets, GestorTickets>();
        serviceCollection.AddScoped<IGestorUsuarios, GestorUsuarios>();
        serviceCollection.AddScoped<IGestorRecompensas, GestorRecompensas>();
    }

    [ExcludeFromCodeCoverage]
    public static void AddConnectionString(this IServiceCollection serviceCollection, string connectionString)
    {
        serviceCollection.AddDbContext<DbContext, ParqueContext>(o => o.UseSqlServer(connectionString));
    }
}
