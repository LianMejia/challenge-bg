namespace ChallengeBG.Modules.Inventario.Bodegas.Api;

public class CreateBodegaDto
{
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;
    public string Direction { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class UpdateBodegaRequestDto
{
    public string Name { get; set; } = string.Empty;

    public string Direction { get; set; } = string.Empty;
    public bool? State { get; set; }
}

public class BodegaResponseDto
{
    public int Id { get; set; }

    public string Uuid { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Direction { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    
}