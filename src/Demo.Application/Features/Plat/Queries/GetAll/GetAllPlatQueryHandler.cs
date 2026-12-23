using Demo.Domain.Interface;
using MediatR;


namespace Demo.Application.Features.Plat.Queries.GetAll;

public class GetAllPlatQueryHandler(
    IPlatRepository repository) : IRequestHandler<GetAllPlatQuery, IReadOnlyList<PlatResponse>>
{
    public async Task<IReadOnlyList<PlatResponse>> Handle(GetAllPlatQuery request, CancellationToken ct)
    {
        var plats = await repository.GetAllAsync(ct);
        return plats.Select(i => new PlatResponse(i.Id, i.Nom, i.Prix, i.Info)).ToList();
    }
}