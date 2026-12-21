using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.DeleteIngredient;

public record DeleteIngredientCommand(Guid Id) : IRequest<bool>;
