using MediatR;

namespace Demo.Application.Ingredient.Queries.GetAllIngredients;

public record GetAllIngredientsQuery() : IRequest<IReadOnlyList<IngredientDto>>;
