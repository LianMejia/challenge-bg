using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Domain.Entity;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Infrastructure.Persistence;

public class CategoriaProductoDbContext : DbContext
{
    public DbSet<CategoriaProducto> CategoriaProductos { get; set; }
    
    public CategoriaProductoDbContext(DbContextOptions<CategoriaProductoDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CategoriaProductoConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}