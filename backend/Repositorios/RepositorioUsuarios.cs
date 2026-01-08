using System.Linq.Expressions;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios;

public class RepositorioUsuarios(DbContext contexto) : Repositorio<Usuario>(contexto)
{
    private readonly DbSet<Usuario> _usuarios = contexto.Set<Usuario>();

    public override List<Usuario> ObtenerTodos(Expression<Func<Usuario, bool>>? predicado = null)
    {
        var usuarios = _usuarios
            .Include(u => u.Tickets)
            .ThenInclude(t => (t as TicketEspecial)!.EventoEspecial)
            .ThenInclude(e => e.AtraccionesIncluidas)
            .ThenInclude(a => a.IncidenciasActivas);

        if(predicado != null)
        {
            return usuarios.Where(predicado).ToList();
        }

        return usuarios.ToList();
    }

    public override Usuario Obtener(Expression<Func<Usuario, bool>> predicado)
    {
        var usuario = _usuarios
            .Include(u => u.Tickets)
            .ThenInclude(t => (t as TicketEspecial).EventoEspecial)
            .ThenInclude(e => e.AtraccionesIncluidas)
            .ThenInclude(a => a.IncidenciasActivas)
            .FirstOrDefault(predicado);
        return usuario;
    }
}
