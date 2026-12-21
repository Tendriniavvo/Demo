using System.Security.Cryptography;
using Demo.Application.Security;
using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.User.ForgotPassword;

public class ForgotPasswordCommandHandler(
    IUserRepository repository,
    IEmailService emailService,
    IUnitOfWork uow) : IRequestHandler<ForgotPasswordCommand, Unit>
{
    private const int TokenExpirationMinutes = 30;

    public async Task<Unit> Handle(ForgotPasswordCommand request, CancellationToken ct)
    {
        var user = await repository.GetByEmailAsync(request.Email, ct);
        if (user is null)
        {
            return Unit.Value;
        }

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var expiryUtc = DateTime.UtcNow.AddMinutes(TokenExpirationMinutes);

        user.SetPasswordResetToken(token, expiryUtc);
        await repository.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        await emailService.SendPasswordResetEmailAsync(user.Email, token, ct);

        return Unit.Value;
    }
}
