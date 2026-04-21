using System.ComponentModel.DataAnnotations.Schema;
using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity;

public class UbicacionProducto : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;

    public string Code { get; set; } = string.Empty;
    [ForeignKey("Bodega")]
    public int BodegaId { get; set; }
}