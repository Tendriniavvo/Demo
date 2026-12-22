using MediatR;

namespace Demo.Application.Features.Product.Commands.Delete;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;