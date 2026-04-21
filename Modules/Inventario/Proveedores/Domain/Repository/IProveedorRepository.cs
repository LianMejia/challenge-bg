namespace ChallengeBG.Modules.Inventario.Proveedores.Domain.Repository;
public interface IProveedorRepository
{
    Task<IEnumerable<Entity.Proveedor>> GetAllAsync();
    Task<Entity.Proveedor?> GetByIdAsync(int id);
    Task AddAsync(Entity.Proveedor categoriaProducto);
    Task UpdateAsync(Entity.Proveedor categoriaProducto);
}