using Dominio;
using Dominio.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Repositorios.Configuraciones;

public static class ConfiguracionUsuario
{
    public static void Configurar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().Property(u => u.Nombre)
            .IsRequired();

        modelBuilder.Entity<Usuario>().Property(u => u.Apellido)
            .IsRequired();

        modelBuilder.Entity<Usuario>().Property(u => u.Email)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .Property<string>("_contrasenaEncriptada")
            .HasColumnName("ContrasenaEncriptada")
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Roles)
            .HasConversion(
                v => string.Join(",", v.Select(r => r.ToString())),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(r => Enum.Parse<TipoRol>(r))
                    .ToList())
            .HasColumnName("Roles")
            .IsRequired()
            .Metadata.SetValueComparer(// ValueComparer: setear como EFCore compara, clona y genera hash de la lista para que detecte cambios.
                new ValueComparer<ICollection<TipoRol>>(
                    (c1, c2) => c1!.SequenceEqual(c2!), // comparar
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v)), // hash
                    c => c.ToList())); // clonar

        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Tickets)
            .WithOne()
            .HasForeignKey("UsuarioId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Usuario>()
            .OwnsMany(u => u.HistorialPuntuacion, r =>
            {
                r.WithOwner().HasForeignKey("UsuarioId");
                r.Property<int>("Id");
                r.HasKey("Id");
                r.ToTable("UsuarioPuntos");
                r.Property(p => p.Puntos).IsRequired();
            });

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario()
            {
                Nombre = "Admin",
                Apellido = "Sistema",
                Email = "admin@sistema.com",
                ContrasenaEncriptada = "$2a$11$18KEGTcEvPUiB.ac0KgpHuutdDOgKyoZx5umY/fzGoALTWLe87gM.", // Admin123$
                Roles = [TipoRol.Administrador],
                Id = 1
            });
    }
}
