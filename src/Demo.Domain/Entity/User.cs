namespace Demo.Domain.Entity;

public class User
{
    public Guid Id { get; private set; }
    public string Nom { get; private set; } = string.Empty;
    public string Prenom { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string HashPassword { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public string? ResetPasswordToken { get; private set; }
    public DateTime? ResetPasswordTokenExpiry { get; private set; }

    private User()
    {
    }

    public User(string nom, string prenom, string email, string hashPassword, string role)
    {
        Id = Guid.NewGuid();
        Nom = nom;
        Prenom = prenom;
        Email = email;
        HashPassword = hashPassword;
        Role = role;
    }

    public static User Create(string nom, string prenom, string email, string hashPassword, string role)
    {
        return new User(nom, prenom, email, hashPassword, role);
    }

    public void SetPasswordResetToken(string token, DateTime expiryUtc)
    {
        ResetPasswordToken = token;
        ResetPasswordTokenExpiry = expiryUtc;
    }

    public void ResetPassword(string newHashPassword)
    {
        HashPassword = newHashPassword;
        ResetPasswordToken = null;
        ResetPasswordTokenExpiry = null;
    }
}