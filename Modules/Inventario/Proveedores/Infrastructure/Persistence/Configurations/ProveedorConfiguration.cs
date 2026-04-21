using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChallengeBG.Modules.Inventario.Proveedores.Infrastructure.Persistence.Configurations;

public class ProveedorConfiguration : IEntityTypeConfiguration<ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor>
{
    public void Configure(EntityTypeBuilder<ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor> builder)
    {
        builder.ToTable("Proveedor");
        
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

        builder.Property(b => b.Descripcion)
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