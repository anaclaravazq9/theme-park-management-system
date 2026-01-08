using Microsoft.EntityFrameworkCore;

namespace Tests.RepositoriosTests;

public class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    public DbSet<TestEntity> TestEntities { get; set; }
}
