using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.Bodegas.Domain.Repository;

namespace ChallengeBG.Modules.Inventario.Bodega.Infrastructure.Persistence.Repositories;

public class BodegaRepository : IBodegaRepository
{
    private readonly BodegaDbContext _context;

    public BodegaRepository(BodegaDbContext context)
    {
        _context = context;
    }

    // ✅ Usar nombre completo de la entidad
    public async Task<IEnumerable<ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega>> GetAllAsync()
    {
        return await _context.Bodegas.ToListAsync();
    }

    public async Task<ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega?> GetByIdAsync(int id)
    {
        return await _context.Bodegas.FindAsync(id);
    }

    public async Task AddAsync(ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega bodega)
    {
        await _context.Bodegas.AddAsync(bodega);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ChallengeBG.Modules.Inventario.Bodegas.Domain.Entity.Bodega bodega)
    {
        _context.Bodegas.Update(bodega);
        await _context.SaveChangesAsync();
    }
}