using System.Net;
using System.Net.Mail;
using Demo.Application.Security;

namespace Demo.Infrastructure.Email;

public class EmailService(EmailSettings settings) : IEmailService
{
    public async Task SendPasswordResetEmailAsync(string email, string temporaryPassword, CancellationToken ct = default)
    {
        using var client = new SmtpClient(settings.Host, settings.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(settings.Username, settings.AppPassword.Replace(" ", ""))
        };

        using var message = new MailMessage(
            email,
            settings.Username,
            $"Code de vérification pour l'email {email} dans Demo App",
            $"Votre mot de passe temporaire est : {temporaryPassword}");

        await client.SendMailAsync(message, ct);
    }
}