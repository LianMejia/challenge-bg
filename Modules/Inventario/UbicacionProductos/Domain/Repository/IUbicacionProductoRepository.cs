namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Repository;
public interface IUbicacionProductoRepository
{
    Task<IEnumerable<Entity.UbicacionProducto>> GetAllAsync();
    Task<Entity.UbicacionProducto?> GetByIdAsync(int id);
    Task AddAsync(Entity.UbicacionProducto categoriaProducto);
    Task UpdateAsync(Entity.UbicacionProducto categoriaProducto);
}