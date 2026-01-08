using System.Linq.Expressions;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios;

public class RepositorioAtracciones(DbContext contexto) : Repositorio<Atraccion>(contexto)
{
    private readonly DbSet<Atraccion> _atracciones = contexto.Set<Atraccion>();

    public override List<Atraccion> ObtenerTodos(Expression<Func<Atraccion, bool>>? predicado = null)
    {
        var atracciones = _atracciones
            .Include(a => a.IncidenciasActivas);

        if(predicado != null)
        {
            return atracciones.Where(predicado).ToList();
        }

        return atracciones.ToList();
    }

    public override Atraccion Obtener(Expression<Func<Atraccion, bool>> predicado)
    {
        var atraccion = _atracciones
            .Include(a => a.IncidenciasActivas)
            .FirstOrDefault(predicado);
        return atraccion;
    }
}
