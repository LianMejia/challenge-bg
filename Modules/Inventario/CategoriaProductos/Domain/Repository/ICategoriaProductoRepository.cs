using ChallengeBG.Modules.Inventario.CategoriaProductos.Domain.Entity;

namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Repository;
public interface ICategoriaProductoRepository
{
    Task<IEnumerable<CategoriaProducto>> GetAllAsync();
    Task<CategoriaProducto?> GetByIdAsync(int id);
    Task AddAsync(CategoriaProducto categoriaProducto);
    Task UpdateAsync(CategoriaProducto categoriaProducto);
}