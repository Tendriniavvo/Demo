using MediatR;

namespace Demo.Application.Features.Product.Commands.Update;

public record UpdateProductCommand(Guid Id, string Nom, string Description, decimal Prix) : IRequest<ProductResponse>;