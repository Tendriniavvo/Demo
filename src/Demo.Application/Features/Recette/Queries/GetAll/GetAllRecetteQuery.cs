using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetAll;

public record GetAllRecetteQuery() : IRequest<IReadOnlyList<RecetteResponse>>;