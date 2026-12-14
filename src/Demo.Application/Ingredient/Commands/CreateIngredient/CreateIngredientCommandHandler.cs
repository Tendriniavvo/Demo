using Demo.Domain.Interface;
using MediatR;
using IngredientEntity = Demo.Domain.Entity.Ingredient;

namespace Demo.Application.Ingredient.Commands.CreateIngredient;

public class CreateIngredientCommandHandler : IRequestHandler<CreateIngredientCommand, IngredientDto>
{
    private readonly IIngredientRepository _repository;

    public CreateIngredientCommandHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IngredientDto> Handle(CreateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = new IngredientEntity(request.Nom, request.Prix, request.Type);
        await _repository.AddAsync(ingredient, cancellationToken);

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
