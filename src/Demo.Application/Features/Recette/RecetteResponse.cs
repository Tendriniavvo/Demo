namespace Demo.Application.Features.Recette;

using Demo.Domain.Entity;

public record RecetteResponse(Guid Id , Guid PlatId , Guid IngredientId , string instruction)
{
    public static RecetteResponse From(Demo.Domain.Entity.Recette r)
        => new(r.Id, r.PlatId, r.IngredientId, r.Instruction);
}