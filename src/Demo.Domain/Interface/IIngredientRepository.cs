using Demo.Domain.Entity;
namespace Demo.Domain.Interface;

public interface IIngredientRepository
{
    Task<Ingredient?> GetByIdAsync(Guid id , CancellationToken ct = default);

    Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken ct = default);
    
    Task AddAsync(Ingredient ingre , CancellationToken ct = default);
    
    Task UpdateAsync(Ingredient ingredient , CancellationToken ct = default);
    
    Task DeleteAsync(Ingredient ingredient , CancellationToken ct = default);

}