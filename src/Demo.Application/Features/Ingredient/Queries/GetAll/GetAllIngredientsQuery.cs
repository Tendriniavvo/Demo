using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetAll;

public record GetAllIngredientsQuery() : IRequest<IReadOnlyList<IngredientResponse>>;
