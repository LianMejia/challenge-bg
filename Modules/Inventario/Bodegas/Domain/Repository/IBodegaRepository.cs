namespace ChallengeBG.Modules.Inventario.Bodegas.Domain.Repository;
public interface IBodegaRepository
{
    Task<IEnumerable<Entity.Bodega>> GetAllAsync();
    Task<Entity.Bodega?> GetByIdAsync(int id);
    Task AddAsync(Entity.Bodega categoriaProducto);
    Task UpdateAsync(Entity.Bodega categoriaProducto);
}