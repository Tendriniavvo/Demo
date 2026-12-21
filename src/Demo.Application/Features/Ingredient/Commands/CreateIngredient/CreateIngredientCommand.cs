using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.CreateIngredient;

public record CreateIngredientCommand(string Nom, double Prix, string Type) : IRequest<IngredientDto>;