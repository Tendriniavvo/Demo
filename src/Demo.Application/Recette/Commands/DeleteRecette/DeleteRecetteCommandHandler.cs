using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Recette.Commands.DeleteRecette;

public class DeleteRecetteCommandHandler : IRequestHandler<DeleteRecetteCommand, bool>
{
    private readonly IRecetteRepository _repository;

    public DeleteRecetteCommandHandler(IRecetteRepository repo)
    {
        _repository = repo ;
    }


    public async Task<bool> Handle(DeleteRecetteCommand request, CancellationToken ct)
    {
        var recette = await _repository.GetByIdAsync(request.Id, ct);
        if(recette is null)
        {
            return false;
        }
        await _repository.DeleteAsync(recette , ct);
        return true;
    }
}