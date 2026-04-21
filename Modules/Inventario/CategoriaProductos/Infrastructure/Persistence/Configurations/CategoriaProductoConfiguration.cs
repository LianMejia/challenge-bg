using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Domain.Entity;

namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Infrastructure.Persistence.Configurations;

public class CategoriaProductoConfiguration : IEntityTypeConfiguration<CategoriaProducto>
{
    public void Configure(EntityTypeBuilder<CategoriaProducto> builder)
    {
        builder.ToTable("CategoriasProductos");
        
        builder.HasKey(cp => cp.Id);
        
        builder.Property(cp => cp.Uuid)
            .IsRequired()
            .HasMaxLength(36);
            
        builder.Property(cp => cp.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(cp => cp.Code)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(cp => cp.State)
            .HasDefaultValue(true);
            
        builder.HasIndex(cp => cp.Uuid)
            .IsUnique();
            
        builder.HasIndex(cp => cp.Code)
            .IsUnique();
    }
}