using Demo.Domain.Interface;
using MediatR;


namespace Demo.Application.Features.Product.Commands.Delete;

public class DeleteProductCommandHandler (IProductRepository _productRepository , IUnitOfWork uow) : IRequestHandler<DeleteProductCommand, bool>
{
    
    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product == null)
        {
            return false;
        }
        await _productRepository.DeleteAsync(product, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}