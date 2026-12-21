using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Plat.Commands.UpdatePlat;

public class UpdatePlatCommandHandler(
    IPlatRepository repository,
    IUnitOfWork uow) : IRequestHandler<UpdatePlatCommand, PlatDto?>
{
    public async Task<PlatDto?> Handle(UpdatePlatCommand request, CancellationToken ct)
    {
        var plat = await repository.GetByIdAsync(request.Id, ct);
        if (plat is null)
        {
            return null;
        }

        plat.Update(request.Nom, request.Prix, request.Info);
        await repository.UpdateAsync(plat, ct);
        await uow.SaveChangesAsync(ct);

        return new PlatDto(plat.Id, plat.Nom, plat.Prix, plat.Info);
    }
}