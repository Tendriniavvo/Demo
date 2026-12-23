using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Plat.Commands.Update;

public class UpdatePlatCommandHandler(
    IPlatRepository repository,
    IUnitOfWork uow) : IRequestHandler<UpdatePlatCommand, PlatResponse?>
{
    public async Task<PlatResponse?> Handle(UpdatePlatCommand request, CancellationToken ct)
    {
        var plat = await repository.GetByIdAsync(request.Id, ct);
        if (plat is null)
        {
            return null;
        }

        plat.Update(request.Nom, request.Prix, request.Info);
        await repository.UpdateAsync(plat, ct);
        await uow.SaveChangesAsync(ct);

        return new PlatResponse(plat.Id, plat.Nom, plat.Prix, plat.Info);
    }
}