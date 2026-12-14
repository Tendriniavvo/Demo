using Demo.Domain.Entity;
using Demo.Domain.Interface;
using Demo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Repositories;

public class IngredientRepository : IIngredientRepository
{
    private readonly AppDbContext _context;

    public IngredientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ingredient?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == id, ct);
    }

    public async Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Ingredients
            .AsNoTracking()
            .OrderBy(i => i.Nom)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        await _context.Ingredients.AddAsync(ingredient, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        _context.Ingredients.Update(ingredient);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        _context.Ingredients.Remove(ingredient);
        await _context.SaveChangesAsync(ct);
    }
}
