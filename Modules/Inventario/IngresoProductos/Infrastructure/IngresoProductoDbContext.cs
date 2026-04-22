using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.IngresoProductos.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.IngresoProductos.Infrastructure.Persistence;

public class IngresoProductoDbContext : DbContext
{
    public DbSet<ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto> IngresoProducto { get; set; }
    
    public IngresoProductoDbContext(DbContextOptions<IngresoProductoDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new IngresoProductoConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}