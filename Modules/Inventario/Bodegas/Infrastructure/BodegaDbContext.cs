using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.Bodegas.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.Bodega.Infrastructure.Persistence;

public class BodegaDbContext : DbContext
{
    public DbSet<ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega> Bodegas { get; set; }
    
    public BodegaDbContext(DbContextOptions<BodegaDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new BodegaConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}