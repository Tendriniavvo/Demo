using MediatR;

namespace Demo.Application.Features.Recette.Commands.Update;

public record UpdateRecetteCommand(Guid Id , Guid PlatId , Guid IngredientId, string Instruction) : IRequest<RecetteResponse>;