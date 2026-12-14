using Demo.Domain.Interface;
using MediatR;


namespace Demo.Application.Plat.Queries.GerAllPlats;

public class GerAllPlatQueryHandler : IRequestHandler<GetAllPlatQuery , IReadOnlyList<PlatDto>>
{
    private readonly IPlatRepository _repository ;

    public GetAllPlatQueryHandler(IPlatRepository repo)
    {
        _repository = repo;
    }


    public async Task<IReadOnlyList<PlatDto>> Handle(GetAllPlatQuery request , cancellationToken ct )
    {
        var plats = await _repository.GetAllAsync(ct);
        return plats.Select(i => new PlatDto(i.Id , i.Nom , i.Prix , i.Info)).ToList();
    }
}