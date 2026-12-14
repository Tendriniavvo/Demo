using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Plat.Queries.GetPlatById;

public class GetPlatByIdQueryHandler : IRequestHandler<GetPlatByIdQuery, IngredientDto?>
{
    private readonly IPlatRepository _repository;

    public GetPlatByIdQueryHandler (IPlatRepository repo)
    {
        _repository = repo;
    }

    public async Task<PlatDto?> Handle(GetPlatByIdQuery request , cancellationToken ct)
    {
        var plat = await _repository.GetByIdAsync(request.Id, ct);
        if(plat is null )
        {
            return null;
        }
        return new PlatDto(plat.Id , plat.Nom , plat.Prox , plat.Info);
    }
}