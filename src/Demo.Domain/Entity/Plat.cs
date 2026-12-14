namespace Demo.Domain.Entity;

public class Plat
{
    public Guid Id {get ; private set; }
    public string Nom { get ; private set ; }
    public double Prix { get ; private set ; }
    public string Info { get ; private set ; }


    private Plat()
    {
        
    }


    public Plat(string nom, double prix, string info)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);


        Id = Guid.NewGuid();
        Nom = nom;
        Prix = prix;
        Info = info;
    }

    public void Update ( string nom , double prix , string info )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);

        Nom = nom.Trim();
        Prix = prix;
        Info = info ;
    }


}