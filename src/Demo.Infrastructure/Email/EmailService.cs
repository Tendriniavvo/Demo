using Demo.Application.Security;
using Microsoft.Extensions.Logging;

namespace Demo.Infrastructure.Email;

public class EmailService(ILogger<EmailService> logger) : IEmailService
{
    public Task SendPasswordResetEmailAsync(string email, string temporaryPassword, CancellationToken ct = default)
    {
        // TODO: Remplacer par un vrai fournisseur SMTP / SendGrid en production.
        logger.LogInformation(
            "Mot de passe temporaire généré pour {Email} : {TemporaryPassword}",
            email,
            temporaryPassword);

        return Task.CompletedTask;
    }
}
