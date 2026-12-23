using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetTries;

public class GetPlatTriesQueryHandler(
    IPlatRepository repository) : IRequestHandler<GetPlatTriesQuery, List<PlatResponse>>
{
    public async Task<List<PlatResponse>> Handle(GetPlatTriesQuery request, CancellationToken ct)
    {
        var plats = await repository.GetTriesAsync(request.triParameters, ct);
        return plats.Select(plat => new PlatResponse(plat.Id, plat.Nom, plat.Prix, plat.Info)).ToList();
    }
}