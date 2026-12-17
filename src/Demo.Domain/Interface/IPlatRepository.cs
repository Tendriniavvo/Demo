using Demo.Domain.Entity;
using Demo.Domain.Common;

namespace Demo.Domain.Interface;

public interface IPlatRepository
{
    Task<Plat?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Plat>> GetAllAsync(CancellationToken ct = default);

    Task AddAsync(Plat plat, CancellationToken ct = default);

    Task UpdateAsync(Plat plat, CancellationToken ct = default);

    Task DeleteAsync(Plat plat, CancellationToken ct = default);

    Task<List<Plat>> GetTriesAsync(TriParameters triParameters, CancellationToken ct = default);
}