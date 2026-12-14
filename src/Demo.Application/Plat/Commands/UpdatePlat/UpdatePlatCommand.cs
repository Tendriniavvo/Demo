using MediatR;

namespace Demo.Application.Plat.Commands.UpdatePlat;

public record UpdatePlatCommand(Guid Id , string nom , double prix, string  info) : IRequest<PlatDto>;