using Demo.Domain.Model;
namespace Demo.Domain.Interface;

public interface IRecetteRepository 
{
    Task<Recettte?> GetByIdAsync(Guid id , CancellationToken ct = default);

    Task<IReadOnlyList<Recette>> GetAllAsync(CancellationToken ct = default);

    Task AddAsync(Recette recette , CancellationToken ct = default);

    Task UpdateAsync(Recette recette , CancellationToken ct = default);

    Task DeleteAsync(Recette revette , CancellationToken ct = default);
}