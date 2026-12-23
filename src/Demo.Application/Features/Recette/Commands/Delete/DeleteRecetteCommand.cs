using MediatR;

namespace Demo.Application.Features.Recette.Commands.Delete;

public record DeleteRecetteCommand(Guid Id) : IRequest<bool>;