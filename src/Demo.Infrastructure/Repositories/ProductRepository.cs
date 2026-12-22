using Demo.Domain.Entity;
using Demo.Domain.Common;
using Demo.Domain.Interface;
using Demo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
	private readonly AppDbContext _context;
	public ProductRepository(AppDbContext context)
	{
		_context = context;
	}
	public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
	{
		return await _context.Products.FindAsync(new object[] { id }, ct);
	}
	public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
	{
		return await _context.Products.ToListAsync(ct);
	}
	public async Task AddAsync(Product product, CancellationToken ct = default)
	{
		await _context.Products.AddAsync(product, ct);
	}
	public async Task UpdateAsync(Product product, CancellationToken ct = default)
	{
		_context.Products.Update(product);
	}
	public async Task DeleteAsync(Product product, CancellationToken ct = default)
	{
		_context.Products.Remove(product);
	}
}