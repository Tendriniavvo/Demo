using MediatR;

namespace Demo.Application.Plat.Commands.DeletePlat;

public record DeletePlatCommand(Guid Id) : IRequest<bool>;