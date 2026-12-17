namespace Demo.Application.Security;

using Demo.Domain.Entity;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool Verify(string password , string hash);
}