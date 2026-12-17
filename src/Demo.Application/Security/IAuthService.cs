namespace Demo.Application.Security;

public interface IAuthRService
{
    Task<string> ValidateUserAsync(string email, string password);
}