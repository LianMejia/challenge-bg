namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Api;

public class CreateUbicacionProductoDto
{
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;
    public string Code { get; set; } = string.Empty;
    public int BodegaId { get; set; } 
}

public class UpdateUbicacionProductoRequestDto
{
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; }
}

public class UbicacionProductoResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Code { get; set; } = string.Empty;
    public int BodegaId { get; set; }
}