using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Repository;

namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Infrastructure.Persistence.Repositories;

public class UbicacionProductoRepository : IUbicacionProductoRepository
{
    private readonly UbicacionProductoDbContext _context;

    public UbicacionProductoRepository(UbicacionProductoDbContext context)
    {
        _context = context;
    }

    // ✅ Usar nombre completo de la entidad
    public async Task<IEnumerable<ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity.UbicacionProducto>> GetAllAsync()
    {
        return await _context.UbicacionProducto.ToListAsync();
    }

    public async Task<ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity.UbicacionProducto?> GetByIdAsync(int id)
    {
        return await _context.UbicacionProducto.FindAsync(id);
    }

    public async Task AddAsync(ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity.UbicacionProducto ubicacionProducto)
    {
        await _context.UbicacionProducto.AddAsync(ubicacionProducto);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ChallengeBG.Modules.Inventario.UbicacionProductos.Domain.Entity.UbicacionProducto ubicacionProducto)
    {
        _context.UbicacionProducto.Update(ubicacionProducto);
        await _context.SaveChangesAsync();
    }
}