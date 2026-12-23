using MediatR;

namespace Demo.Application.Features.Product.Queries.GetById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductResponse?>;