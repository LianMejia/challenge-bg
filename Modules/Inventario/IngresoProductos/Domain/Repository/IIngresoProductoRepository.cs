namespace ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Repository;
public interface IIngresoProductoRepository
{
    Task<IEnumerable<Entity.IngresoProducto>> GetAllAsync();
    Task<Entity.IngresoProducto?> GetByIdAsync(int id);
    Task AddAsync(Entity.IngresoProducto categoriaProducto);
    Task UpdateAsync(Entity.IngresoProducto categoriaProducto);
}