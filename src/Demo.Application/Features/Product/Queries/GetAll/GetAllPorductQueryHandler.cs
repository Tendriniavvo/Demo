using Demo.Domain.Interface;
using MediatR;



namespace Demo.Application.Features.Product.Queries.GetAll;

public class GetAllProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetAllProductQuery, IReadOnlyList<ProductDto>>
{
	
	public async Task<IReadOnlyList<ProductDto>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
	{
		var products = await productRepository.GetAllAsync(cancellationToken);
		return products.Select(p => new ProductDto(p.Id, p.Nom, p.Description, p.Prix)).ToList();
	}
}
