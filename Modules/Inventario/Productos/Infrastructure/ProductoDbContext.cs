using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.Productos.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.Productos.Infrastructure.Persistence;

public class ProductoDbContext : DbContext
{
    public DbSet<ChallengeBG.Modules.Inventario.Productos.Domain.Entity.Producto> Producto { get; set; }
    
    public ProductoDbContext(DbContextOptions<ProductoDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProductoConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}