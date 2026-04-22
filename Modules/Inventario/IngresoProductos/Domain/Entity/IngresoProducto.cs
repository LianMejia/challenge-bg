using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity;

public class IngresoProducto : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public bool? State { get; set; } = true;
    public string Observation { get; set; } = string.Empty;
    public int BodegaId { get; set; }
    public int UbicacionId { get; set; }
    public int ProductoId { get; set; }
}