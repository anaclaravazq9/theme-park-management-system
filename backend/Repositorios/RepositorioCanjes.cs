using System.Linq.Expressions;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios;

public class RepositorioCanjes(DbContext contexto) : Repositorio<Canje>(contexto)
{
    private readonly DbSet<Canje> _canjes = contexto.Set<Canje>();

    public override List<Canje> ObtenerTodos(Expression<Func<Canje, bool>>? predicado = null)
    {
        var canjes = _canjes
            .Include(c => c.Recompensa)
            .Include(c => c.Visitante);

        if(predicado != null)
        {
            return canjes.Where(predicado).ToList();
        }

        return canjes.ToList();
    }
}
