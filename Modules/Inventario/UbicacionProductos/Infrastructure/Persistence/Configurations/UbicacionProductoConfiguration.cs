using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity;
using ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity;

namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Infrastructure.Persistence.Configurations;

public class UbicacionProductoConfiguration : IEntityTypeConfiguration<UbicacionProducto>
{
    public void Configure(EntityTypeBuilder<UbicacionProducto> builder)
    {
        builder.ToTable("UbicacionProducto");
        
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
            
        builder.Property(b => b.State)
            .HasDefaultValue(true);
            
        builder.HasIndex(b => b.Uuid)
            .IsUnique();
            
        builder.HasIndex(b => b.Code)
            .IsUnique();
            
        // Configurar la FK sin crear la tabla Bodega
        builder.Property(e => e.BodegaId)
            .IsRequired();
    }
}