using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Commands.UpdateIngredient;

public class UpdateIngredientCommandHandler : IRequestHandler<UpdateIngredientCommand, IngredientDto?>
{
    private readonly IIngredientRepository _repository;

    public UpdateIngredientCommandHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IngredientDto?> Handle(UpdateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        ingredient.Update(request.Nom, request.Prix, request.Type);
        await _repository.UpdateAsync(ingredient, cancellationToken);

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
