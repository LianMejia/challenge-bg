namespace ChallengeBG.Modules.Inventario.Proveedores.Api;

public class CreateProveedorDto
{
    public string Name { get; set; } = string.Empty;
    public bool? State { get; set; } = true;
    public string Descripcion { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class UpdateProveedorRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool? State { get; set; }
}

public class ProveedorResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}