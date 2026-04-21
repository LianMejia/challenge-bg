namespace ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Repository;
public interface IMotivoIngresoRepository
{
    Task<IEnumerable<Entity.MotivoIngreso>> GetAllAsync();
    Task<Entity.MotivoIngreso?> GetByIdAsync(int id);
    Task AddAsync(Entity.MotivoIngreso categoriaProducto);
    Task UpdateAsync(Entity.MotivoIngreso categoriaProducto);
}