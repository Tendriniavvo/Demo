using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.UpdateIngredient;

public record UpdateIngredientCommand(Guid Id, string Nom, double Prix, string Type) : IRequest<IngredientDto?>;
