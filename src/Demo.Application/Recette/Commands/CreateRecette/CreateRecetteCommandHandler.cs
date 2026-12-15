using Demo.Domain.Interface;
using MediatR;
using Demo.Domain.Entity;
using RecetteEntity = Demo.Domain.Entity.Recette;

namespace Demo.Application.Recette.Commands.CreateRecette;

public class CreateRecetteCommandHandler : IRequestHandler<CreateRecetteCommand , RecetteDto>
{
    private readonly IRecetteRepository recetteRepo;
    private readonly IPlatRepository platRepo;
    private readonly IIngredientRepository ingRepo;

    public CreateRecetteCommandHandler (IRecetteRepository recetterepo, IPlatRepository platrepo , IIngredientRepository ingrepo)
    {
        recetteRepo = recetterepo;
        platRepo = platrepo ;
        ingRepo = ingrepo ;
    }

    public async Task<RecetteDto> Handle(CreateRecetteCommand request , CancellationToken ct)
    {
        var plat = await platRepo.GetByIdAsync(request.PlatId, ct);

        var ingredient = await ingRepo.GetByIdAsync(request.IngredientId, ct);

        var recette = new RecetteEntity(plat , ingredient , request.Instruction);

        await recetteRepo.AddAsync(recette , ct );
        
        return new RecetteDto(recette.Id , recette.PlatId , recette.IngredientId , recette.Instruction);
    }
}