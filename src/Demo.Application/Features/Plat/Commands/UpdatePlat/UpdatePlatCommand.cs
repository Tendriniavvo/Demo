using MediatR;

namespace Demo.Application.Features.Plat.Commands.UpdatePlat;

public record UpdatePlatCommand(Guid Id, string Nom, double Prix, string Info) : IRequest<PlatDto?>;