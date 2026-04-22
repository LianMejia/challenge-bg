using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Repository;

namespace ChallengeBG.Modules.Inventario.IngresoProductos.Infrastructure.Persistence.Repositories;

public class IngresoProductoRepository : IIngresoProductoRepository
{
    private readonly IngresoProductoDbContext _context;

    public IngresoProductoRepository(IngresoProductoDbContext context)
    {
        _context = context;
    }

    // ✅ Usar nombre completo de la entidad
    public async Task<IEnumerable<ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto>> GetAllAsync()
    {
        return await _context.IngresoProducto.ToListAsync();
    }

    public async Task<ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto?> GetByIdAsync(int id)
    {
        return await _context.IngresoProducto.FindAsync(id);
    }

    public async Task AddAsync(ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto ingresoProducto)
    {
        await _context.IngresoProducto.AddAsync(ingresoProducto);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ChallengeBG.Modules.Inventario.IngresoProductos.Domain.Entity.IngresoProducto ingresoProducto)
    {
        _context.IngresoProducto.Update(ingresoProducto);
        await _context.SaveChangesAsync();
    }
}