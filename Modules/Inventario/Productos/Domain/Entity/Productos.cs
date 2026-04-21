using System.ComponentModel.DataAnnotations.Schema;
using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Inventario.Productos.Domain.Entity;

public class Producto : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool? State { get; set; } = true;

    public string Code { get; set; } = string.Empty;

    public int? Stock { get; set; }
    public bool RequiereLote { get; set; } = false;

    [ForeignKey("CategoriaProducto")]
    public int CategoriaProductoId { get; set; }
}