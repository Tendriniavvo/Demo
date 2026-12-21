using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetIngredientById;

public class GetIngredientByIdQueryHandler(
    IIngredientRepository repository) : IRequestHandler<GetIngredientByIdQuery, IngredientDto?>
{
    public async Task<IngredientDto?> Handle(GetIngredientByIdQuery request, CancellationToken cancellationToken)
    {
        var ingredient = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
