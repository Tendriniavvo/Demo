using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetById;

public class GetPlatByIdQueryHandler(
    IPlatRepository repository) : IRequestHandler<GetPlatByIdQuery, PlatResponse?>
{
    public async Task<PlatResponse?> Handle(GetPlatByIdQuery request, CancellationToken ct)
    {
        var plat = await repository.GetByIdAsync(request.Id, ct);
        if (plat is null)
        {
            return null;
        }

        return new PlatResponse(plat.Id, plat.Nom, plat.Prix, plat.Info);
    }
}