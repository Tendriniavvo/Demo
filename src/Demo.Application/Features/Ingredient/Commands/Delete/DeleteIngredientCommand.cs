using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.Delete;

public record DeleteIngredientCommand(Guid Id) : IRequest<bool>;
