using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.Proveedores.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.Proveedores.Infrastructure.Persistence;

public class ProveedorDbContext : DbContext
{
    public DbSet<ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor> Proveedor { get; set; }
    
    public ProveedorDbContext(DbContextOptions<ProveedorDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProveedorConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}