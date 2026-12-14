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

    public async Task<Plat?> GetByIdAsync(Guid id , cancellationToken ct )
    {
        return await _context.Plats.FirstOrDefaultAsync(i => i.Id == id, ct);
    }

    public async Task<IReadOnlyList<Plat>> GetAllAsync(CancellationToken ct)
    {
        return await _context.Plats
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AddAsync(Plat plat , cancellationToken ct )
    {
        await _context.Plats.AddAsync(plat , ct);
        await _context.SaveChangesAsync(ct);

    }

    public async Task UpdateAsync (Plat plat , cancellationToken ct )
    {
        _context.Plats.Update(plat, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async DeleteAsync(Plat plat , cancellationToken ct )
    {
        _context.Plats.Remove(plat);
        await _context.SaveChangesAsync(ct);
    }


}