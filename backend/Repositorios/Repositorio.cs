using System.Linq.Expressions;
using IRepositorios;
using Microsoft.EntityFrameworkCore;

namespace Repositorios;

public class Repositorio<T>(DbContext contexto) : IRepositorio<T>
    where T : class
{
    private readonly DbSet<T> _entidades = contexto.Set<T>();

    public bool Existe(Expression<Func<T, bool>> predicado)
    {
        return _entidades.Any(predicado);
    }

    public void Agregar(T entidad)
    {
        _entidades.Add(entidad);
        contexto.SaveChanges();
    }

    public virtual List<T> ObtenerTodos(Expression<Func<T, bool>>? predicado = null)
    {
        if(predicado == null)
        {
            return _entidades.ToList();
        }

        return _entidades.Where(predicado).ToList();
    }

    public virtual T Obtener(Expression<Func<T, bool>> predicado)
    {
        var entidad = _entidades.FirstOrDefault(predicado);
        return entidad;
    }

    public void Eliminar(T entidad)
    {
        _entidades.Remove(entidad);
        contexto.SaveChanges();
    }

    public void Actualizar(T entidad)
    {
        _entidades.Update(entidad);
        contexto.SaveChanges();
    }
}
