using Demo.Domain.Interface;
using MediatR;
using IngredientEntity = Demo.Domain.Entity.Ingredient;


namespace Demo.Application.Features.Ingredient.Commands.Create;

public class CreateIngredientCommandHandler(
    INotificationService notificationService, 
    IIngredientRepository repository,
    IUnitOfWork uow) : IRequestHandler<CreateIngredientCommand, IngredientResponse>
{
    public async Task<IngredientResponse> Handle(CreateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = new IngredientEntity(request.Nom, request.Prix, request.Type);
        await repository.AddAsync(ingredient, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        await notificationService.NotifyAllAsync(
            $"Nouvel ingrédient ajouté : {ingredient.Nom} ({ingredient.Prix} - {ingredient.Type})",
            cancellationToken);

        return new IngredientResponse(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
