using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetPlatById;

public class GetPlatByIdQueryHandler(
    IPlatRepository repository) : IRequestHandler<GetPlatByIdQuery, PlatDto?>
{
    public async Task<PlatDto?> Handle(GetPlatByIdQuery request, CancellationToken ct)
    {
        var plat = await repository.GetByIdAsync(request.Id, ct);
        if (plat is null)
        {
            return null;
        }

        return new PlatDto(plat.Id, plat.Nom, plat.Prix, plat.Info);
    }
}