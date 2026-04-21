namespace ChallengeBG.Modules.Inventario.Productos.Api;

public class CreateProductoDto
{
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool? State { get; set; } = true;

    public int? Stock { get; set; }

    public bool RequiereLote { get; set; } = false;
    public string Code { get; set; } = string.Empty;
    public int CategoriaProductoId { get; set; } 
}

public class UpdateProductoRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool? State { get; set; }
    public int? Stock { get; set; }
    public bool RequiereLote { get; set; } = false;
}

public class ProductoResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string? State { get; set; }
    public int? Stock { get; set; }
    public bool RequiereLote { get; set; } = false;
    public string Code { get; set; } = string.Empty;
    public int CategoriaProductoId { get; set; }
}