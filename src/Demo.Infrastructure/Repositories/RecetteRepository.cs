using Demo.Domain.Entity;
using Demo.Domain.Interface;
using Demo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Demo.Infrastructure.Repositories;

public class RecetteRepository : IRecetteRepository
{
    private readonly AppDbContext _context;

    public RecetteRepository(AppDbContext db)
    {
        _context = db ;
    }

    public async Task<Recette?> GetByIdAsync(Guid id , CancellationToken ct = default)
    {
        return await _context.Recettes.FirstOrDefaultAsync(r => r.Id == id , ct);

    }

    public async Task<IReadOnlyList<Recette>> GetAllAsync (CancellationToken ct = default)
    {
        return await _context.Recettes.AsNoTracking().ToListAsync(ct);
    }

    public async Task AddAsync(Recette recette , CancellationToken ct = default)
    {
        await _context.Recettes.AddAsync(recette , ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Recette recette , CancellationToken ct = default)
    {
        _context.Recettes.Update(recette);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Recette recette , CancellationToken ct = default)
    {
        _context.Recettes.Remove(recette);
        await _context.SaveChangesAsync(ct);
    }
}