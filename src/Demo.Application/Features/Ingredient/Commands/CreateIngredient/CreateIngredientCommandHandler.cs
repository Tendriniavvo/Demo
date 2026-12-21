using Demo.Domain.Interface;
using MediatR;
using IngredientEntity = Demo.Domain.Entity.Ingredient;

namespace Demo.Application.Features.Ingredient.Commands.CreateIngredient;

public class CreateIngredientCommandHandler(
    IIngredientRepository repository,
    IUnitOfWork uow) : IRequestHandler<CreateIngredientCommand, IngredientDto>
{
    public async Task<IngredientDto> Handle(CreateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = new IngredientEntity(request.Nom, request.Prix, request.Type);
        await repository.AddAsync(ingredient, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
