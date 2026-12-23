using Demo.Domain.Interface;
using MediatR;
using PlatEntity = Demo.Domain.Entity.Plat;

namespace Demo.Application.Features.Plat.Commands.Create;


public class CreatePlatCommandHandler(
    IPlatRepository repository,
    IUnitOfWork uow) : IRequestHandler<CreatePlatCommand, PlatResponse>
{
    public async Task<PlatResponse> Handle(CreatePlatCommand request, CancellationToken ct)
    {
        var plat = new PlatEntity(request.nom, request.prix, request.info);
        await repository.AddAsync(plat, ct);
        await uow.SaveChangesAsync(ct);

        return new PlatResponse(plat.Id, plat.Nom, plat.Prix, plat.Info);
    }
}