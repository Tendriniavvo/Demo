using MediatR;

namespace Demo.Application.Features.Plat.Commands.Delete;

public record DeletePlatCommand(Guid Id) : IRequest<bool>;