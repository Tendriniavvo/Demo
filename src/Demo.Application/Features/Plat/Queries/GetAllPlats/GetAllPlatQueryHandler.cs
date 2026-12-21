using Demo.Domain.Interface;
using MediatR;


namespace Demo.Application.Features.Plat.Queries.GetAllPlats;

public class GetAllPlatQueryHandler(
    IPlatRepository repository) : IRequestHandler<GetAllPlatQuery, IReadOnlyList<PlatDto>>
{
    public async Task<IReadOnlyList<PlatDto>> Handle(GetAllPlatQuery request, CancellationToken ct)
    {
        var plats = await repository.GetAllAsync(ct);
        return plats.Select(i => new PlatDto(i.Id, i.Nom, i.Prix, i.Info)).ToList();
    }
}