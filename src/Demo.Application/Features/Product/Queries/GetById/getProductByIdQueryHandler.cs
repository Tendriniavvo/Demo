using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Product.Queries.GetById;

public class GetProductByIdQueryHandler(IProductRepository productRepository) : IRequestHandler<GetProductByIdQuery, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id);
        if (product == null)
        {
            return null;
        }
        return new ProductResponse(product.Id, product.Nom, product.Description, product.Prix);
    }
}