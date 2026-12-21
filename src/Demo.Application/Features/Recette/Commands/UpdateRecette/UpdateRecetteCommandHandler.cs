using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Recette.Commands.UpdateRecette;

public class UpdateRecetteCommandHandler(
    IPlatRepository platRepo,
    IIngredientRepository ingRepo,
    IRecetteRepository recetteRepo,
    IUnitOfWork uow) : IRequestHandler<UpdateRecetteCommand, RecetteDto>
{
    public async Task<RecetteDto> Handle(UpdateRecetteCommand request, CancellationToken ct)
    {
        var plat = await platRepo.GetByIdAsync(request.PlatId, ct);

        var ingredient = await ingRepo.GetByIdAsync(request.IngredientId, ct);

        var recette = await recetteRepo.GetByIdAsync(request.Id, ct);

        recette.Update(plat, ingredient, request.Instruction);
        await recetteRepo.UpdateAsync(recette, ct);
        await uow.SaveChangesAsync(ct);

        return new RecetteDto(recette.Id, recette.PlatId, recette.IngredientId, recette.Instruction);
    }
}