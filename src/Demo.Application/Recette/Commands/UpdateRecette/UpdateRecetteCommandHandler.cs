using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Recette.Commands.UpdateRecette;

public class UpdateRecetteCommandHandler : IRequestHandler<UpdateRecetteCommand , RecetteDto>
{
    private readonly IPlatRepository _platRepo ;
    
    private readonly IIngredientRepository _ingRepo ; 

    private readonly IRecetteRepository _recetteRepo ; 

    public UpdateRecetteCommandHandler(IPlatRepository repoPlat , IIngredientRepository ingRepo , IRecetteRepository recetteRepo)
    {
        _platRepo = repoPlat ;
        _ingRepo = ingRepo ; 
        _recetteRepo = recetteRepo ;
    }

    public async Task<RecetteDto> Handle(UpdateRecetteCommand request , CancellationToken ct)
    {
        var plat = await _platRepo.GetByIdAsync(request.PlatId , ct);

        var ingredient = await _ingRepo.GetByIdAsync(request.IngredientId , ct);

        var recette = await _recetteRepo.GetByIdAsync(request.Id , ct);

        recette.Update(plat , ingredient , request.Instruction);
        await _recetteRepo.UpdateAsync(recette , ct);

        return new RecetteDto(recette.Id , recette.PlatId , recette.IngredientId , recette.Instruction);


    }
}