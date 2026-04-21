using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.Productos.Domain.Repository;

namespace ChallengeBG.Modules.Inventario.Productos.Infrastructure.Persistence.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly ProductoDbContext _context;

    public ProductoRepository(ProductoDbContext context)
    {
        _context = context;
    }

    // ✅ Usar nombre completo de la entidad
    public async Task<IEnumerable<ChallengeBG.Modules.Inventario.Productos.Domain.Entity.Producto>> GetAllAsync()
    {
        return await _context.Producto.ToListAsync();
    }

    public async Task<ChallengeBG.Modules.Inventario.Productos.Domain.Entity.Producto?> GetByIdAsync(int id)
    {
        return await _context.Producto.FindAsync(id);
    }

    public async Task AddAsync(ChallengeBG.Modules.Inventario.Productos.Domain.Entity.Producto producto)
    {
        await _context.Producto.AddAsync(producto);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ChallengeBG.Modules.Inventario.Productos.Domain.Entity.Producto producto)
    {
        _context.Producto.Update(producto);
        await _context.SaveChangesAsync();
    }
}