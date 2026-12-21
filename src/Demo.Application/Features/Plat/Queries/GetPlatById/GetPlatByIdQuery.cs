using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetPlatById;

public record GetPlatByIdQuery(Guid Id) : IRequest<PlatDto?>;