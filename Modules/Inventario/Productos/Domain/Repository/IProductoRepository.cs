namespace ChallengeBG.Modules.Inventario.Productos.Domain.Repository;
public interface IProductoRepository
{
    Task<IEnumerable<Entity.Producto>> GetAllAsync();
    Task<Entity.Producto?> GetByIdAsync(int id);
    Task AddAsync(Entity.Producto categoriaProducto);
    Task UpdateAsync(Entity.Producto categoriaProducto);
}