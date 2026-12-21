using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetPlatTries;

public class GetPlatTriesQueryHandler(
    IPlatRepository repository) : IRequestHandler<GetPlatTriesQuery, List<PlatDto>>
{
    public async Task<List<PlatDto>> Handle(GetPlatTriesQuery request, CancellationToken ct)
    {
        var plats = await repository.GetTriesAsync(request.triParameters, ct);
        return plats.Select(plat => new PlatDto(plat.Id, plat.Nom, plat.Prix, plat.Info)).ToList();
    }
}