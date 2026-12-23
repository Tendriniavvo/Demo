using MediatR;
using Demo.Domain.Entity;

namespace Demo.Application.Features.Recette.Commands.Create;

public record CreateRecetteCommand(Guid Id , Guid PlatId, Guid IngredientId, string Instruction): IRequest<RecetteResponse>;