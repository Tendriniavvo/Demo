using MediatR;

namespace Demo.Application.Features.Recette.Commands.UpdateRecette;

public record UpdateRecetteCommand(Guid Id , Guid PlatId , Guid IngredientId, string Instruction) : IRequest<RecetteDto>;