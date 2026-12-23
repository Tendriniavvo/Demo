using Demo.Domain.Interface;
using MediatR;
using Demo.Domain.Entity;
using RecetteEntity = Demo.Domain.Entity.Recette;

namespace Demo.Application.Features.Recette.Commands.Create;

public class CreateRecetteCommandHandler(
    IRecetteRepository recetteRepo,
    IPlatRepository platRepo,
    IIngredientRepository ingRepo,
    IUnitOfWork uow) : IRequestHandler<CreateRecetteCommand, RecetteResponse>
{
    public async Task<RecetteResponse> Handle(CreateRecetteCommand request, CancellationToken ct)
    {
        var plat = await platRepo.GetByIdAsync(request.PlatId, ct);

        var ingredient = await ingRepo.GetByIdAsync(request.IngredientId, ct);

        var recette = new RecetteEntity(plat, ingredient, request.Instruction);

        await recetteRepo.AddAsync(recette, ct);
        await uow.SaveChangesAsync(ct);

        return new RecetteResponse(recette.Id, recette.PlatId, recette.IngredientId, recette.Instruction);
    }
}