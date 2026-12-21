using Demo.Application.Security;
using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.User.ResetPassword;

public class ResetPasswordCommandHandler(
    IUserRepository repository,
    IPasswordHasher passwordHasher,
    IUnitOfWork uow) : IRequestHandler<ResetPasswordCommand, Unit>
{
    public async Task<Unit> Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        var user = await repository.GetByResetTokenAsync(request.Token, ct);

        if (user is null || user.ResetPasswordTokenExpiry is null || user.ResetPasswordTokenExpiry < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Token de réinitialisation invalide ou expiré.");
        }

        var newHash = passwordHasher.Hash(request.NewPassword);
        user.ResetPassword(newHash);

        await repository.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
