using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetAllIngredients;

public record GetAllIngredientsQuery() : IRequest<IReadOnlyList<IngredientDto>>;
