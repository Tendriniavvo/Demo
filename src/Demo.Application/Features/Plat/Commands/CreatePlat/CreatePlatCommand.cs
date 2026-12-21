using MediatR;

namespace Demo.Application.Features.Plat.Commands.CreatePlat;

public record CreatePlatCommand(string nom , double prix , string info): IRequest<PlatDto>;


