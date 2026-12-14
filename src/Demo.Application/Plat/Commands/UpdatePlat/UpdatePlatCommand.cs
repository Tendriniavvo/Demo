using MediatR;

namespace Demo.Application.Plat.Commands.UpdatePlat;

public record UpdatePlatCommand(Guid Id, string Nom, double Prix, string Info) : IRequest<PlatDto?>;