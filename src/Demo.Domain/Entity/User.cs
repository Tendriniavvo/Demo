namespace Demo.Domain.Entity;

public class User
{
    public Guid Id { get; private set;  }
    public string Nom { get; private set;  }
    public string Prenom { get; private set; }
    public string Email { get; private set; }
    public string HashPassword { get , private set; }
    public string Role { get; private set; }

    public User (string nom, string prenom, string email, string hashPassword , string role )
    {
        Id = Guid.NewGuid();
        Nom = nom;
        Prenom = prenom;
        Email = email;
        HashPassword = hashPassword;
        Role = role; 
    })

    public Create(string nom, string prenom, string email, string hashPassword, string role)
    {
        return new User(nom,prenom , email , hashPassword, role);
    }
}