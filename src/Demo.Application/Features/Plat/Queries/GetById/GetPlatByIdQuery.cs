using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetById;

public record GetPlatByIdQuery(Guid Id) : IRequest<PlatResponse?>;