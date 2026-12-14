using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Queries.GetAllIngredients;

public class GetAllIngredientsQueryHandler : IRequestHandler<GetAllIngredientsQuery, IReadOnlyList<IngredientDto>>
{
    private readonly IIngredientRepository _repository;

    public GetAllIngredientsQueryHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<IngredientDto>> Handle(GetAllIngredientsQuery request, CancellationToken cancellationToken)
    {
        var ingredients = await _repository.GetAllAsync(cancellationToken);
        return ingredients
            .Select(i => new IngredientDto(i.Id, i.Nom, i.Prix, i.Type))
            .ToList();
    }
}
