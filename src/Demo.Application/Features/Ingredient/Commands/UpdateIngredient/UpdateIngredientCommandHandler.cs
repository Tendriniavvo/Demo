using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.UpdateIngredient;

public class UpdateIngredientCommandHandler(
    IIngredientRepository repository,
    IUnitOfWork uow) : IRequestHandler<UpdateIngredientCommand, IngredientDto?>
{
    public async Task<IngredientDto?> Handle(UpdateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        ingredient.Update(request.Nom, request.Prix, request.Type);
        await repository.UpdateAsync(ingredient, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
