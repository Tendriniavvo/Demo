using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetIngredientById;

public record GetIngredientByIdQuery(Guid Id) : IRequest<IngredientDto?>;
