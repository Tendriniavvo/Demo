namespace Demo.Domain.Entity;

public class Recettte
{
    public Guid Id {get ; private set; }
    public Guid PlatId {get ; private set ; }
    public Plat plat { get ; private set ;}
    public Guid IngredientId {get ; private set ;}
    public Ingredient ingredient {get ; private set ;} 
    public string Instruction {get ; private set; }

    public Recettte(Plat p , Ingredient in , string intru)
    {
        Id = Guid.newGuid();
        PlatId = p.Id;
        plat = p;
        IngredientId = in.Id;
        ingredient = in ;
        Instruction = instru;
    }




}