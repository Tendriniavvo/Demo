using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetById;

public record GetRecetteByIdQuery(Guid Id) : IRequest<RecetteResponse?>;