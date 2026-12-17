using Demo.Domain.Entity;
using Demo.Domain.Common;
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
        await _context.Plats.AddAsync(plat, ct);
    }

    public Task UpdateAsync(Plat plat, CancellationToken ct = default)
    {
        _context.Plats.Update(plat);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Plat plat, CancellationToken ct = default)
    {
        _context.Plats.Remove(plat);
        return Task.CompletedTask;
    }

    public async Task<List<Plat>> GetTriesAsync(TriParameters parametres, CancellationToken ct = default)
    {
        var query = _context.Plats.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(parametres.Nom))
        {
            query = query.Where(p => p.Nom.Contains(parametres.Nom));
        }

        if (parametres.PrixMin.HasValue)
        {
            var prixMin = (double)parametres.PrixMin.Value;
            query = query.Where(p => p.Prix >= prixMin);
        }

        if (parametres.PrixMax.HasValue)
        {
            var prixMax = (double)parametres.PrixMax.Value;
            query = query.Where(p => p.Prix <= prixMax);
        }

        query = parametres.TriPar?.Trim().ToLowerInvariant() switch
        {
            "nom" => parametres.TriDesc ? query.OrderByDescending(p => p.Nom) : query.OrderBy(p => p.Nom),
            "prix" => parametres.TriDesc ? query.OrderByDescending(p => p.Prix) : query.OrderBy(p => p.Prix),
            _ => query
        };

        query = query.Skip(parametres.Skip).Take(parametres.Take);

        return await query.ToListAsync(ct);
    }


}