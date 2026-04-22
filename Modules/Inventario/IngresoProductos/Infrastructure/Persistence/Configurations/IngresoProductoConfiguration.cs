using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChallengeBG.Modules.Inventario.IngresoProductos.Infrastructure.Persistence.Configurations;

public class IngresoProductoConfiguration : IEntityTypeConfiguration<ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto>
{
    public void Configure(EntityTypeBuilder<ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto> builder)
    {
        builder.ToTable("IngresoProducto");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Uuid)
            .IsRequired()
            .HasMaxLength(36);

        builder.Property(b => b.Observation)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.BodegaId)
            .IsRequired();

        builder.Property(e => e.UbicacionId)
            .IsRequired();

        builder.Property(e => e.ProductoId)
            .IsRequired();
    }
}