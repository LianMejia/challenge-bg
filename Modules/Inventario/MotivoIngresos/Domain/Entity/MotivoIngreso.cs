using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity;

public class MotivoIngreso : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}