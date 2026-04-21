namespace ChallengeBG.Modules.Inventario.LoteProductos.Domain.Repository;
public interface ILoteProductoRepository
{
    Task<IEnumerable<Entity.LoteProducto>> GetAllAsync();
    Task<Entity.LoteProducto?> GetByIdAsync(int id);
    Task AddAsync(Entity.LoteProducto loteProductos);
    Task UpdateAsync(Entity.LoteProducto loteProductos);
}