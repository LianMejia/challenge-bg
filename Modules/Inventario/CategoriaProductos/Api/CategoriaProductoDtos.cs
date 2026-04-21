namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Api;

public class CreateCategoriaProductoDto
{
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;
    public string Code { get; set; } = string.Empty;
}

public class UpdateCategoriaProductoRequestDto
{
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; }
}

public class CategoriaProductoResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Code { get; set; } = string.Empty;
}