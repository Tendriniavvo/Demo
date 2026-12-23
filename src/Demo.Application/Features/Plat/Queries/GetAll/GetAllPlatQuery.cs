using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetAll;

public record GetAllPlatQuery() : IRequest<IReadOnlyList<PlatResponse>>;