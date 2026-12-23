using MediatR;

namespace Demo.Application.Features.Product.Queries.GetAll;

public record GetAllProductQuery : IRequest<IReadOnlyList<ProductResponse>>;