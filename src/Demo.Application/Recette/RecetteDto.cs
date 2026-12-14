namespace Demo.Application.Recette;

using Demo.Domain.Entity;

public record RecetteDto(Guid Id , Guid PlatId , Guid IngredientId , string instruction);