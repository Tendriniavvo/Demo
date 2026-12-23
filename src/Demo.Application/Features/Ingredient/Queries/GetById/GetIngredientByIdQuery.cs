using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetById;

public record GetIngredientByIdQuery(Guid Id) : IRequest<IngredientResponse?>;
