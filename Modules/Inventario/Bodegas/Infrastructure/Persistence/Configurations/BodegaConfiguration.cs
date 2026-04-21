using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChallengeBG.Modules.Inventario.Bodegas.Infrastructure.Persistence.Configurations;

public class BodegaConfiguration : IEntityTypeConfiguration<ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega>
{
    public void Configure(EntityTypeBuilder<ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega> builder)
    {
        builder.ToTable("Bodega");
        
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

        builder.Property(b => b.Direction)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(b => b.State)
            .HasDefaultValue(true);
            
        builder.HasIndex(b => b.Uuid)
            .IsUnique();
            
        builder.HasIndex(b => b.Code)
            .IsUnique();
    }
}