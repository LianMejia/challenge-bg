using System.ComponentModel.DataAnnotations.Schema;
using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity;

public class LoteProducto : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool? State { get; set; } = true;

    public string Code { get; set; } = string.Empty;

    [ForeignKey("Producto")]
    public int ProductoId { get; set; }
    [ForeignKey("Proveedor")]
    public int ProveedorId { get; set; }
}