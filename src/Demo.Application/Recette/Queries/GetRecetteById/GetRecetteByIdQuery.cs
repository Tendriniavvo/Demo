using MediatR;

namespace Demo.Application.Recette.Queries.GetRecetteById;

public record GetRecetteByIdQuery(Guid Id) : IRequest<RecetteDto?>;