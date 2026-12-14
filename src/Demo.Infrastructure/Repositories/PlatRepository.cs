using Demo.Domain.Entity;
using Demo.Domain.Interface;
using Demo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Demo.Infrastructure.Repositories;

public class PlatRepository : IPlatRepository 
{
    private readonly AppDbContext _context;

    public PlatRepository(AppDbContext db)
    {
        _context = db ;
    }

    public async Task<Plat?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Plats.FirstOrDefaultAsync(i => i.Id == id, ct);
    }

    public async Task<IReadOnlyList<Plat>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Plats
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AddAsync(Plat plat, CancellationToken ct = default)
    {
        await _context.Plats.AddAsync(plat , ct);
        await _context.SaveChangesAsync(ct);

    }

    public async Task UpdateAsync(Plat plat, CancellationToken ct = default)
    {
        _context.Plats.Update(plat);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Plat plat, CancellationToken ct = default)
    {
        _context.Plats.Remove(plat);
        await _context.SaveChangesAsync(ct);
    }


}