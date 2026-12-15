using MediatR;

namespace Demo.Application.Recette.Queries.GetAllRecettes;

public record GetAllRecetteQuery() : IRequest<IReadOnlyList<RecetteDto>>;