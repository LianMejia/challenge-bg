using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.LoteProductos.Domain.Repository;

namespace ChallengeBG.Modules.Inventario.LoteProductos.Infrastructure.Persistence.Repositories;

public class LoteProductoRepository : ILoteProductoRepository
{
    private readonly LoteProductoDbContext _context;

    public LoteProductoRepository(LoteProductoDbContext context)
    {
        _context = context;
    }

    // ✅ Usar nombre completo de la entidad
    public async Task<IEnumerable<ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity.LoteProducto>> GetAllAsync()
    {
        return await _context.LoteProducto.ToListAsync();
    }

    public async Task<ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity.LoteProducto?> GetByIdAsync(int id)
    {
        return await _context.LoteProducto.FindAsync(id);
    }

    public async Task AddAsync(ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity.LoteProducto producto)
    {
        await _context.LoteProducto.AddAsync(producto);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ChallengeBG.Modules.Inventario.LoteProductos.Domain.Entity.LoteProducto producto)
    {
        _context.LoteProducto.Update(producto);
        await _context.SaveChangesAsync();
    }
}