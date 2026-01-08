using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Repositorios.Contexto;

namespace Tests.RepositoriosTests.Contexto;

public static class ParqueContextFactory
{
    public static ParqueContext CrearContextoEnMemoria(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<ParqueContext>()
            .UseSqlite(connection)
            .Options;

        var contexto = new ParqueContext(options);
        contexto.Database.EnsureCreated();
        return contexto;
    }
}
