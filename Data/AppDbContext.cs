using Microsoft.EntityFrameworkCore;
using PlantillaExamenWeb2.Models;

namespace PlantillaExamenWeb2.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<ProductoEjemplo> ProductosEjemplo => Set<ProductoEjemplo>();

    // [EDITAR EN EXAMEN]: agrega un DbSet por cada modelo nuevo.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<ProductoEjemplo>().ToTable("productos_ejemplo");

        // [EDITAR EN EXAMEN]: agrega un ToTable("nombre_tabla") por cada modelo nuevo.

        modelBuilder.Entity<ProductoEjemplo>()
            .Property(p => p.Precio)
            .HasPrecision(18, 2);

        // [EDITAR EN EXAMEN]: configura aquí tus relaciones 1:N con HasOne/WithMany/HasForeignKey/OnDelete(DeleteBehavior.Restrict).

        // modelBuilder.Entity<TablaHija>(entity =>
        // {
        //     entity.HasOne(h => h.PropiedadPadre)
        //           .WithMany()
        //           .HasForeignKey(h => h.PadreId)
        //           .OnDelete(DeleteBehavior.Restrict);
        // });
    }
}
