using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity;

namespace ChallengeBG.Modules.Inventario.LoteProductos.Infrastructure.Persistence.Configurations;

public class LoteProductoConfiguration : IEntityTypeConfiguration<LoteProducto>
{
    public void Configure(EntityTypeBuilder<LoteProducto> builder)
    {
        builder.ToTable("LoteProducto");
        
        builder.HasKey(b => b.Id);
        
        builder.Property(b => b.Uuid)
            .IsRequired()
            .HasMaxLength(36);
            
        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.Descripcion)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.Precio)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(b => b.Code)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(b => b.State)
            .HasDefaultValue(true);
            
        builder.HasIndex(b => b.Uuid)
            .IsUnique();
            
        builder.HasIndex(b => b.Code)
            .IsUnique();
            
        builder.Property(e => e.ProductoId)
            .IsRequired();

        builder.Property(e => e.ProveedorId)
            .IsRequired();
    }
}