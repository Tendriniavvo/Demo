using MediatR;

namespace Demo.Application.Features.Plat.Commands.Create;

public record CreatePlatCommand(string nom , double prix , string info): IRequest<PlatResponse>;


