using MediatR;

namespace Demo.Application.Features.Plat.Commands.Update;

public record UpdatePlatCommand(Guid Id, string Nom, double Prix, string Info) : IRequest<PlatResponse?>;