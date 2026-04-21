using ChallengeBG.Shared.Common;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity;

namespace ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity;

public class Bodega : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;

    public string Direction { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}