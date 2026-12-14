using MediatR;

namespace Demo.Application.Plat.Commands.DeletePlat;

public record DeletePlatCommand(Guid id) : IRequest<bool>;