using MediatR;

namespace Demo.Application.Features.Recette.Commands.DeleteRecette;

public record DeleteRecetteCommand(Guid Id) : IRequest<bool>;