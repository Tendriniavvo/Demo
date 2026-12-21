using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetAllIngredients;

public class GetAllIngredientsQueryHandler(
    IIngredientRepository repository) : IRequestHandler<GetAllIngredientsQuery, IReadOnlyList<IngredientDto>>
{
    public async Task<IReadOnlyList<IngredientDto>> Handle(GetAllIngredientsQuery request, CancellationToken cancellationToken)
    {
        var ingredients = await repository.GetAllAsync(cancellationToken);
        return ingredients
            .Select(i => new IngredientDto(i.Id, i.Nom, i.Prix, i.Type))
            .ToList();
    }
}
