using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Commands.DeleteIngredient;

public class DeleteIngredientCommandHandler : IRequestHandler<DeleteIngredientCommand, bool>
{
    private readonly IIngredientRepository _repository;

    public DeleteIngredientCommandHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return false;
        }

        await _repository.DeleteAsync(ingredient, cancellationToken);
        return true;
    }
}
