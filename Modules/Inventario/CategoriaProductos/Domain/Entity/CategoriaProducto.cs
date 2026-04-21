using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Domain.Entity;

public class CategoriaProducto : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;
    public string Code { get; set; } = string.Empty;
}