using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ChallengeBG.Modules.Inventario.Productos.Domain.Entity;
using ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity;

namespace ChallengeBG.Modules.Inventario.Productos.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Producto");
        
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

        builder.Property(b => b.Stock)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(b => b.Code)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(b => b.State)
            .HasDefaultValue(true);

        builder.Property(b => b.RequiereLote)
            .HasDefaultValue(false);
            
        builder.HasIndex(b => b.Uuid)
            .IsUnique();
            
        builder.HasIndex(b => b.Code)
            .IsUnique();
            
        builder.Property(e => e.CategoriaProductoId)
            .IsRequired();
    }
}