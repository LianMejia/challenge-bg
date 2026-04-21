using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity;

public class Proveedor : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;

    public string Descripcion { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}