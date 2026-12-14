using MediatR;

namespace Demo.Application.Ingredient.Commands.DeleteIngredient;

public record DeleteIngredientCommand(Guid Id) : IRequest<bool>;
