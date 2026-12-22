using Demo.Domain.Interface;
using MediatR;
using Demo.Domain.Entity;
using ProductEntity = Demo.Domain.Entity.Product;

namespace Demo.Application.Features.Product.Commands.Create;

public class CreateProductCommandHandler(IProductRepository repository , IUnitOfWork uow) : IRequestHandler<CreateProductCommand, ProductDto>
{
    
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var product = new ProductEntity(request.Nom, request.Description, request.Prix);
        await repository.AddAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return new ProductDto(product.Id, product.Nom, product.Description, product.Prix);
    }
}