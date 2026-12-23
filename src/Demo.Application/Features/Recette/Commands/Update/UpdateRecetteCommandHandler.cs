using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Recette.Commands.Update;

public class UpdateRecetteCommandHandler(
    IPlatRepository platRepo,
    IIngredientRepository ingRepo,
    IRecetteRepository recetteRepo,
    IUnitOfWork uow) : IRequestHandler<UpdateRecetteCommand, RecetteResponse>
{
    public async Task<RecetteResponse> Handle(UpdateRecetteCommand request, CancellationToken ct)
    {
        var plat = await platRepo.GetByIdAsync(request.PlatId, ct);

        var ingredient = await ingRepo.GetByIdAsync(request.IngredientId, ct);

        var recette = await recetteRepo.GetByIdAsync(request.Id, ct);

        recette.Update(plat, ingredient, request.Instruction);
        await recetteRepo.UpdateAsync(recette, ct);
        await uow.SaveChangesAsync(ct);

        return new RecetteResponse(recette.Id, recette.PlatId, recette.IngredientId, recette.Instruction);
    }
}