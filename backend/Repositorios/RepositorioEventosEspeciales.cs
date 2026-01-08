using System.Linq.Expressions;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios;

public class RepositorioEventosEspeciales(DbContext contexto) : Repositorio<EventoEspecial>(contexto)
{
    private readonly DbSet<EventoEspecial> _eventosEspeciales = contexto.Set<EventoEspecial>();
    public override List<EventoEspecial> ObtenerTodos(Expression<Func<EventoEspecial, bool>>? predicado = null)
    {
        var eventos = _eventosEspeciales
            .Include(e => e.AtraccionesIncluidas)
            .ThenInclude(a => a.IncidenciasActivas);

        if(predicado != null)
        {
            return eventos.Where(predicado).ToList();
        }

        return eventos.ToList();
    }

    public override EventoEspecial Obtener(Expression<Func<EventoEspecial, bool>> predicado)
    {
        var evento = _eventosEspeciales
            .Include(e => e.AtraccionesIncluidas)
            .ThenInclude(a => a.IncidenciasActivas)
            .FirstOrDefault(predicado);
        return evento;
    }
}
