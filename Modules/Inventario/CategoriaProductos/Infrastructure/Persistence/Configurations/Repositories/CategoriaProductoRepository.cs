using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Domain.Entity;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Repository;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Infrastructure.Persistence;

namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Infrastructure.Persistence.Repositories;

public class CategoriaProductoRepository : ICategoriaProductoRepository
{
    private readonly CategoriaProductoDbContext _context;

    public CategoriaProductoRepository(CategoriaProductoDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoriaProducto>> GetAllAsync()
    {
        return await _context.CategoriaProductos.ToListAsync();
    }

    public async Task<CategoriaProducto?> GetByIdAsync(int id)
    {
        return await _context.CategoriaProductos.FindAsync(id);
    }

    public async Task AddAsync(CategoriaProducto categoriaProducto)
    {
        await _context.CategoriaProductos.AddAsync(categoriaProducto);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CategoriaProducto categoriaProducto)
    {
        _context.CategoriaProductos.Update(categoriaProducto);
        await _context.SaveChangesAsync();
    }
}