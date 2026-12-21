namespace Demo.Application.Features.Recette;

using Demo.Domain.Entity;

public record RecetteDto(Guid Id , Guid PlatId , Guid IngredientId , string instruction)
{
    public static RecetteDto From(Demo.Domain.Entity.Recette r)
        => new(r.Id, r.PlatId, r.IngredientId, r.Instruction);
}