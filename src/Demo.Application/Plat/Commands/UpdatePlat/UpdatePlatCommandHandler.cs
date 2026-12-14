using Demo.Domain.interface;

using MediatR;

namespace Demo.Application.Plat.Commands.UpdatePlat;

public class UpdatePlatCommandHandler : IRequestHandler<UpdatePlatCommand , PlatDto>
{
    private readonly IPlatRepository _repository;

    public UpdatePlatCommandHandler(IPlatRepository repo)
    {
        _repository = repo ; 
    }

    public async Task<PlatDto> Handle(UpdateIngredientCommand request , cancellationToken ct )
    {
        var plat = await _repository.GetByIdAsync(request.Id , ct );
        if(plat is null)
        {
            return null;
        }
        plat.Update(request.Nom , request.Prix , request.Info);
        await _repository.UpdateAsync(plat , ct);
        
        return new PlatDto(plat.Id , plat.Nom , plat.Prix , plat.Info);
    }
}