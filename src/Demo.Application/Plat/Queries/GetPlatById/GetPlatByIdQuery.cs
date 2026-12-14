using MediatR;

namespace Demo.Application.Plat.Queries.GetPlatById;

public record GetPlatByIdQuery(Guid Id) : IRequest<PlatDto?>;