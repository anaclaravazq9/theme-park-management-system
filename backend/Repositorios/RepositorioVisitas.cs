using System.Linq.Expressions;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorios;

public class RepositorioVisitas(DbContext contexto) : Repositorio<Visita>(contexto)
{
    private readonly DbSet<Visita> _visitas = contexto.Set<Visita>();
    public override List<Visita> ObtenerTodos(Expression<Func<Visita, bool>>? predicado = null)
    {
        var visitas = _visitas
            .Include(v => v.Visitante) // Solo se incluye el usuario y la atracción (sin otras entidades relacionadas) porque es lo único que el sistema y lógica actual requiere
            .Include(v => v.AtraccionVisitada);

        if(predicado != null)
        {
            return visitas.Where(predicado).ToList();
        }

        return visitas.ToList();
    }

    public override Visita Obtener(Expression<Func<Visita, bool>> predicado)
    {
        var visita = _visitas.
            Include(v => v.Visitante) // Solo se incluye el Usuario y la Atracción (sin otras entidades relacionadas) porque es lo único que el sistema y lógica actual requiere
            .Include(v => v.AtraccionVisitada)
            .FirstOrDefault(predicado);
        return visita;
    }
}
