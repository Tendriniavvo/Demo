using Demo.Domain.Interface;
using MediatR;


namespace Demo.Application.Features.Plat.Commands.DeletePlat;


public class DeletePlatCommandHandler(
    IPlatRepository repository,
    IUnitOfWork uow) : IRequestHandler<DeletePlatCommand, bool>
{
    public async Task<bool> Handle(DeletePlatCommand request, CancellationToken ct)
    {
        var plat = await repository.GetByIdAsync(request.Id, ct);
        if (plat is null)
        {
            return false;
        }
        await repository.DeleteAsync(plat, ct);
        await uow.SaveChangesAsync(ct);
        return true;
    }
}