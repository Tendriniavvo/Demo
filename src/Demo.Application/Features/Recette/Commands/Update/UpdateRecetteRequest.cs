namespace Demo.Application.Features.Recette.Commands.Update;

public record UpdateRecetteRequest(Guid PlatId, Guid IngredientId, string Instruction);
