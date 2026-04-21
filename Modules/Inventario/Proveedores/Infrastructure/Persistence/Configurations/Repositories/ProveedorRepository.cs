using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Inventario.Proveedores.Domain.Repository;

namespace ChallengeBG.Modules.Inventario.Proveedores.Infrastructure.Persistence.Repositories;

public class ProveedorRepository : IProveedorRepository
{
    private readonly ProveedorDbContext _context;

    public ProveedorRepository(ProveedorDbContext context)
    {
        _context = context;
    }

    // ✅ Usar nombre completo de la entidad
    public async Task<IEnumerable<ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor>> GetAllAsync()
    {
        return await _context.Proveedor.ToListAsync();
    }

    public async Task<ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor?> GetByIdAsync(int id)
    {
        return await _context.Proveedor.FindAsync(id);
    }

    public async Task AddAsync(ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor proveedor)
    {
        await _context.Proveedor.AddAsync(proveedor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ChallengeBG.Modules.Inventario.Proveedores.Domain.Entity.Proveedor proveedor)
    {
        _context.Proveedor.Update(proveedor);
        await _context.SaveChangesAsync();
    }
}