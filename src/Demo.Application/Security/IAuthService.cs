namespace Demo.Application.Security;

public interface IAuthService
{
    Task<string> ValidateUserAsync(string email, string password, CancellationToken ct = default);
}