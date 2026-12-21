using MediatR;
using Demo.Domain.Entity;

namespace Demo.Application.Features.Recette.Commands.CreateRecette;

public record CreateRecetteCommand(Guid Id , Guid PlatId, Guid IngredientId, string Instruction): IRequest<RecetteDto>;