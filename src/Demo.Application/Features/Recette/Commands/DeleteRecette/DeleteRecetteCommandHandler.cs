using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Recette.Commands.DeleteRecette;

public class DeleteRecetteCommandHandler(
    IRecetteRepository repository,
    IUnitOfWork uow) : IRequestHandler<DeleteRecetteCommand, bool>
{
    public async Task<bool> Handle(DeleteRecetteCommand request, CancellationToken ct)
    {
        var recette = await repository.GetByIdAsync(request.Id, ct);
        if (recette is null)
        {
            return false;
        }

        await repository.DeleteAsync(recette, ct);
        await uow.SaveChangesAsync(ct);
        return true;
    }
}