namespace ChallengeBG.Modules.Inventario.LoteProductos.Api;

public class CreateLoteProductoDto
{
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool? State { get; set; } = true;
    public string Code { get; set; } = string.Empty;
    public int ProductoId { get; set; } 
    public int ProveedorId { get; set; }
}

public class UpdateLoteProductoRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool? State { get; set; }
}

public class LoteProductoResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string? State { get; set; }
    public string Code { get; set; } = string.Empty;
    public int ProductoId { get; set; } 
    public int ProveedorId { get; set; }
}