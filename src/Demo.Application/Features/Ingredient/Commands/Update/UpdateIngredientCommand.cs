using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.Update;

public record UpdateIngredientCommand(Guid Id, string Nom, double Prix, string Type) : IRequest<IngredientResponse?>;
