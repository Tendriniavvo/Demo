using Demo.Domain.Interface;
using MediatR;


namespace Demo.Application.Plat.Commands.DeletePlat;


public class DeletePlatCommandHandler : IRequestHandler<DeletePlatCommand, bool>
{
    private readonly IPlatRepository _repository;

    public DeletePlatCommandHandler(IPlatRepository repo)
    {
        _repository = repo;
    }


    public async task<bool> Handle(DeletePlatCommand request , cancellationToken ct)
    {
        var plat = await _repository.GetByIdAsync(request.Id,ct);
        if(plat is null)
        {
            return false;
        }
        await _repository.DeleteAsync(plat, ct);
        return true;
    }
}