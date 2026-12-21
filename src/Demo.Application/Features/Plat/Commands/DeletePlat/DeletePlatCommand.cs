using MediatR;

namespace Demo.Application.Features.Plat.Commands.DeletePlat;

public record DeletePlatCommand(Guid Id) : IRequest<bool>;