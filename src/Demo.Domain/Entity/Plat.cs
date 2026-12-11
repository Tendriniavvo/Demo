namespace Demo.Domain.Entity;

public class Plat
{
    public Guid Id {get ; private set; }
    public string Nom { get ; private set ; }
    public double Prix { get ; private set ; }
    public string Info { get ; private set ; }


    public Plat(string nom , double prix , string info)
    {
        Id = Guid.newGuid();
        Nom = nom ;
        Prix = prix ;
        Info = info ;
    }


}