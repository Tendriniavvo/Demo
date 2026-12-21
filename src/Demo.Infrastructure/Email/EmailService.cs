using Demo.Application.Security;
using Microsoft.Extensions.Logging;

namespace Demo.Infrastructure.Email;

public class EmailService(ILogger<EmailService> logger) : IEmailService
{
    public Task SendPasswordResetEmailAsync(string email, string resetToken, CancellationToken ct = default)
    {
        // TODO: Remplacer par un vrai fournisseur SMTP / SendGrid en production.
        logger.LogInformation(
            "Demande de réinitialisation de mot de passe pour {Email}. Token : {ResetToken}",
            email,
            resetToken);

        return Task.CompletedTask;
    }
}
