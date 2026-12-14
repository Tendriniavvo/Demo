using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Queries.GetIngredientById;

public class GetIngredientByIdQueryHandler : IRequestHandler<GetIngredientByIdQuery, IngredientDto?>
{
    private readonly IIngredientRepository _repository;

    public GetIngredientByIdQueryHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IngredientDto?> Handle(GetIngredientByIdQuery request, CancellationToken cancellationToken)
    {
        var ingredient = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
