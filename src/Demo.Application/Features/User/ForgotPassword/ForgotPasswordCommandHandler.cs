using System.Security.Cryptography;
using Demo.Application.Security;
using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.User.ForgotPassword;

public class ForgotPasswordCommandHandler(
    IUserRepository repository,
    IPasswordHasher passwordHasher,
    IEmailService emailService,
    IUnitOfWork uow) : IRequestHandler<ForgotPasswordCommand, Unit>
{
    public async Task<Unit> Handle(ForgotPasswordCommand request, CancellationToken ct)
    {
        var user = await repository.GetByEmailAsync(request.Email, ct);
        if (user is null)
        {
            return Unit.Value;
            Console.WriteLine($">>>>>>>>>>>Aucun utilisateur trouvé avec l'email '{request.Email}'.<<<<<<<<<<<<<<<<<<");
        }

        var temporaryPassword = Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        var newHash = passwordHasher.Hash(temporaryPassword);

        user.ResetPassword(newHash);
        await repository.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        await emailService.SendPasswordResetEmailAsync(user.Email, temporaryPassword, ct);

        return Unit.Value;
    }
}
