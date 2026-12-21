namespace Demo.Application.Security;

public interface IEmailService
{
    Task SendPasswordResetEmailAsync(string email, string resetToken, CancellationToken ct = default);
}
