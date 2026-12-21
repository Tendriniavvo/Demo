namespace Demo.Application.Security;

public interface IEmailService
{
    Task SendPasswordResetEmailAsync(string email, string temporaryPassword, CancellationToken ct = default);
}
