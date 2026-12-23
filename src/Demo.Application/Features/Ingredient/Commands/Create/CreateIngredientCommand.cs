using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.Create;

public record CreateIngredientCommand(string Nom, double Prix, string Type) : IRequest<IngredientResponse>;