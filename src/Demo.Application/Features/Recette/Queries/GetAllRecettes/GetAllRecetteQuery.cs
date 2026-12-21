using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetAllRecettes;

public record GetAllRecetteQuery() : IRequest<IReadOnlyList<RecetteDto>>;