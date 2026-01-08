using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<TipoProducto> TipoProductos { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>().ToTable("producto");
        modelBuilder.Entity<Producto>().Property(c => c.Id).HasColumnName("id");
        modelBuilder.Entity<Producto>().Property(c => c.IdTipo).HasColumnName("id_tipo");
        modelBuilder.Entity<Producto>().Property(c => c.Descripcion).HasColumnName("descripcion");
        modelBuilder.Entity<Producto>().Property(c => c.Valor).HasColumnName("valor");
        modelBuilder.Entity<Producto>().Property(c => c.Costo).HasColumnName("costo");
        
        // Configurar relación de clave foránea
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.TipoProducto)
            .WithMany()
            .HasForeignKey(p => p.IdTipo)
            .HasConstraintName("fk_producto_tipo_producto")
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TipoProducto>().ToTable("tipo_producto");
        modelBuilder.Entity<TipoProducto>().Property(c => c.Id).HasColumnName("id");
        modelBuilder.Entity<TipoProducto>().Property(c => c.Tipo).HasColumnName("tipo");
    }
}