using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.Ingredient.Queries.GetAll;

public class GetAllIngredientsQueryHandler(
    IIngredientRepository repository) : IRequestHandler<GetAllIngredientsQuery, IReadOnlyList<IngredientResponse>>
{
    public async Task<IReadOnlyList<IngredientResponse>> Handle(GetAllIngredientsQuery request, CancellationToken cancellationToken)
    {
        var ingredients = await repository.GetAllAsync(cancellationToken);
        return ingredients
            .Select(i => new IngredientResponse(i.Id, i.Nom, i.Prix, i.Type))
            .ToList();
    }
}
