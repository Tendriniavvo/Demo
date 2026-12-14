using MediatR;

namespace Demo.Application.Ingredient.Queries.GetIngredientById;

public record GetIngredientByIdQuery(Guid Id) : IRequest<IngredientDto?>;
