using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Repository;

namespace ChallengeBG.Modules.Inventario.MotivoIngresos.Infrastructure.Persistence.Repositories;

public class MotivoIngresoRepository : IMotivoIngresoRepository
{
    private readonly MotivoIngresoDbContext _context;

    public MotivoIngresoRepository(MotivoIngresoDbContext context)
    {
        _context = context;
    }

    // ✅ Usar nombre completo de la entidad
    public async Task<IEnumerable<ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso>> GetAllAsync()
    {
        return await _context.MotivoIngresos.ToListAsync();
    }

    public async Task<ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso?> GetByIdAsync(int id)
    {
        return await _context.MotivoIngresos.FindAsync(id);
    }

    public async Task AddAsync(ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso bodega)
    {
        await _context.MotivoIngresos.AddAsync(bodega);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ChallengeBG.Modules.Inventario.MotivoIngresos.Domain.Entity.MotivoIngreso bodega)
    {
        _context.MotivoIngresos.Update(bodega);
        await _context.SaveChangesAsync();
    }
}