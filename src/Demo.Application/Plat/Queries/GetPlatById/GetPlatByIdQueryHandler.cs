using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Plat.Queries.GetPlatById;

public class GetPlatByIdQueryHandler : IRequestHandler<GetPlatByIdQuery, PlatDto?>
{
    private readonly IPlatRepository _repository;

    public GetPlatByIdQueryHandler (IPlatRepository repo)
    {
        _repository = repo;
    }

    public async Task<PlatDto?> Handle(GetPlatByIdQuery request, CancellationToken ct)
    {
        var plat = await _repository.GetByIdAsync(request.Id, ct);
        if(plat is null )
        {
            return null;
        }
        return new PlatDto(plat.Id, plat.Nom, plat.Prix, plat.Info);
    }
}