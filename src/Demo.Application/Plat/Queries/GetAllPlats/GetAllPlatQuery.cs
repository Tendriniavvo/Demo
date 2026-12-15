using MediatR;

namespace Demo.Application.Plat.Queries.GetAllPlats;

public record GetAllPlatQuery() : IRequest<IReadOnlyList<PlatDto>>;