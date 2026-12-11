namespace Demo.Domain.Entity;

public class Ingredient
{
    public Guid Id { get ; private set ;}
    public string Nom { get ; private set ;}
    public double Prix {get ; private set ;}
    public string Type { get ; private set ;}

    public Ingredient(string nom , double prix , string type )
    {
        Id = Guid.newGuid();
        Nom = nom ;
        Prix = prix ; 
        Type = type ;
    }


}
