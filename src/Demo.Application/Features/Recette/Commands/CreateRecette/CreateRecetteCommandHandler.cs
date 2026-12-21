using Demo.Domain.Interface;
using MediatR;
using Demo.Domain.Entity;
using RecetteEntity = Demo.Domain.Entity.Recette;

namespace Demo.Application.Features.Recette.Commands.CreateRecette;

public class CreateRecetteCommandHandler(
    IRecetteRepository recetteRepo,
    IPlatRepository platRepo,
    IIngredientRepository ingRepo,
    IUnitOfWork uow) : IRequestHandler<CreateRecetteCommand, RecetteDto>
{
    public async Task<RecetteDto> Handle(CreateRecetteCommand request, CancellationToken ct)
    {
        var plat = await platRepo.GetByIdAsync(request.PlatId, ct);

        var ingredient = await ingRepo.GetByIdAsync(request.IngredientId, ct);

        var recette = new RecetteEntity(plat, ingredient, request.Instruction);

        await recetteRepo.AddAsync(recette, ct);
        await uow.SaveChangesAsync(ct);

        return new RecetteDto(recette.Id, recette.PlatId, recette.IngredientId, recette.Instruction);
    }
}