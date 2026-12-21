using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Ingredient.Commands.DeleteIngredient;

public class DeleteIngredientCommandHandler(
    IIngredientRepository repository,
    IUnitOfWork uow) : IRequestHandler<DeleteIngredientCommand, bool>
{
    public async Task<bool> Handle(DeleteIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return false;
        }

        await repository.DeleteAsync(ingredient, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
