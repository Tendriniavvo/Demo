using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetRecetteById;

public record GetRecetteByIdQuery(Guid Id) : IRequest<RecetteDto?>;