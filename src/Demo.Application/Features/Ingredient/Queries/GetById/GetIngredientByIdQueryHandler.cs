using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetById;

public class GetIngredientByIdQueryHandler(
    IIngredientRepository repository) : IRequestHandler<GetIngredientByIdQuery, IngredientResponse?>
{
    public async Task<IngredientResponse?> Handle(GetIngredientByIdQuery request, CancellationToken cancellationToken)
    {
        var ingredient = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        return new IngredientResponse(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
