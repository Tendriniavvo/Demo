using MediatR;

namespace Demo.Application.Ingredient.Commands.UpdateIngredient;

public record UpdateIngredientCommand(Guid Id, string Nom, double Prix, string Type) : IRequest<IngredientDto?>;
