using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Infrastructure.Persistence;

public class UbicacionProductoDbContext : DbContext
{
    public DbSet<ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity.UbicacionProducto> UbicacionProducto { get; set; }
    
    public UbicacionProductoDbContext(DbContextOptions<UbicacionProductoDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UbicacionProductoConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}