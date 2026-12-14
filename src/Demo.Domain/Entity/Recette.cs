namespace Demo.Domain.Entity;

public class Recette
{
    public Guid Id { get; private set; }
    public Guid PlatId { get; private set; }
    public Plat plat { get; private set; }
    public Guid IngredientId { get; private set; }
    public Ingredient ingredient { get; private set; }
    public string Instruction { get; private set; }

    private Recette()
    {

    }

    public Recette(Plat p, Ingredient ing, string instruction)
    {
        Id = Guid.NewGuid();
        PlatId = p.Id;
        plat = p;
        IngredientId = ing.Id;
        ingredient = ing;
        Instruction = instruction;
    }

    public void Update(Plat p , Ingredient i , string instruction)
    {
        PlatId = p.Id;
        plat = p;
        IngredientId = i.Id;
        ingredient = i;
        Instruction = instruction ;
    }
}