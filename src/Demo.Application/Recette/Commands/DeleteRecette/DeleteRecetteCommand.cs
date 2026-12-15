using MediatR;

namespace Demo.Application.Recette.Commands.DeleteRecette;

public record DeleteRecetteCommand(Guid Id) : IRequest<bool>;