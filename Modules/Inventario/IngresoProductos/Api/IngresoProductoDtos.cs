namespace ChallengeBG.Modules.Inventario.IngresoProductos.Api;

public class CreateIngresoProductoDto
{
    public bool? State { get; set; } = true;
    public string Observation { get; set; } = string.Empty;
    public int BodegaId { get; set; }
    public int UbicacionId { get; set; }
    public int ProductoId { get; set; }
}

public class UpdateIngresoProductoRequestDto
{
    public string Observation { get; set; } = string.Empty;
}

public class IngresoProductoResponseDto
{
    public int Id { get; set; }
    public string? State { get; set; }
    public string Observation { get; set; } = string.Empty;
    public int BodegaId { get; set; }
    public int UbicacionId { get; set; }
    public int ProductoId { get; set; }
}