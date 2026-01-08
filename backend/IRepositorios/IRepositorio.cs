using System.Linq.Expressions;

namespace IRepositorios;

public interface IRepositorio<T>
    where T : class
{
    bool Existe(Expression<Func<T, bool>> predicado);

    void Agregar(T entidad);

    List<T> ObtenerTodos(Expression<Func<T, bool>>? predicado = null);

    T Obtener(Expression<Func<T, bool>> predicado);

    void Eliminar(T entidad);

    void Actualizar(T entidad);
}
