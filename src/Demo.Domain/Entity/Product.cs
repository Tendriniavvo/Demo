namespace Demo.Domain.Entity;

public class  Product
{
    public Guid Id { get; private set; }
    public string Nom { get; private set; }
    public string Description { get; private set; }
    public decimal Prix { get; private set; }

    public Product(string nom, string description, decimal prix)
    {
        Id = Guid.NewGuid();
        Nom = nom;
        Description = description;
        Prix = prix;
    }

    public void Update(string nom, string description, decimal prix)
    {
        Nom = nom;
        Description = description;
        Prix = prix;
    }
}