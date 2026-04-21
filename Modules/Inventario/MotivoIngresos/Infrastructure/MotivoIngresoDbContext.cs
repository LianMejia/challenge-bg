using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Inventario.MotivoIngresos.Infrastructure.Persistence;

public class MotivoIngresoDbContext : DbContext
{
    public DbSet<ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso> MotivoIngresos { get; set; }
    
    public MotivoIngresoDbContext(DbContextOptions<MotivoIngresoDbContext> options) 
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new MotivoIngresoConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}