using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetAllPlats;

public record GetAllPlatQuery() : IRequest<IReadOnlyList<PlatDto>>;