using MediatR;

namespace Demo.Application.Plat.Queries.GerAllPlats;

public record GetAllPlatQuery() : IRequest<IReadOnlyList<PlatDto>>;