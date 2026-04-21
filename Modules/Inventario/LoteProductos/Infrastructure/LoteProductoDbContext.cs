using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.LoteProductos.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.LoteProductos.Infrastructure.Persistence;

public class LoteProductoDbContext : DbContext
{
    public DbSet<ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity.LoteProducto> LoteProducto { get; set; }
    
    public LoteProductoDbContext(DbContextOptions<LoteProductoDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new LoteProductoConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}