namespace Demo.Domain.Entity;

public class Ingredient
{
    public Guid Id { get; private set; }
    public string Nom { get; private set; } = string.Empty;
    public double Prix { get; private set; }
    public string Type { get; private set; } = string.Empty;

    private Ingredient()
    {
    }

    public Ingredient(string nom, double prix, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);

        Id = Guid.NewGuid();
        Nom = nom.Trim();
        Prix = prix;
        Type = type.Trim();
    }

    public void Update(string nom, double prix, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);

        Nom = nom.Trim();
        Prix = prix;
        Type = type.Trim();
    }
}
