using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.Update;

public class UpdateIngredientCommandHandler(
    IIngredientRepository repository,
    IUnitOfWork uow) : IRequestHandler<UpdateIngredientCommand, IngredientResponse?>
{
    public async Task<IngredientResponse?> Handle(UpdateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        ingredient.Update(request.Nom, request.Prix, request.Type);
        await repository.UpdateAsync(ingredient, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        return new IngredientResponse(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
