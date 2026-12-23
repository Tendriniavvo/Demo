using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Product.Commands.Update;

public class UpdateProductCommandHandler(IProductRepository _repository , IUnitOfWork uow) : IRequestHandler<UpdateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await _repository.GetByIdAsync(request.Id, ct);
        if (product is null)
        {
            throw new Exception($"Product with Id {request.Id} not found.");
        }
        product.Update(request.Nom, request.Description, request.Prix);
        await _repository.UpdateAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return new ProductResponse(product.Id, product.Nom, product.Description, product.Prix);
    }
}