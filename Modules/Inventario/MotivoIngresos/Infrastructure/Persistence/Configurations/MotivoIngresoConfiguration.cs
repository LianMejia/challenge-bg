using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChallengeBG.Modules.Inventario.MotivoIngresos.Infrastructure.Persistence.Configurations;

public class MotivoIngresoConfiguration : IEntityTypeConfiguration<ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso>
{
    public void Configure(EntityTypeBuilder<ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso> builder)
    {
        builder.ToTable("MotivoIngreso");
        
        builder.HasKey(b => b.Id);
        
        builder.Property(b => b.Uuid)
            .IsRequired()
            .HasMaxLength(36);
            
        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(b => b.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.Description)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.HasIndex(b => b.Uuid)
            .IsUnique();
            
        builder.HasIndex(b => b.Code)
            .IsUnique();
    }
}