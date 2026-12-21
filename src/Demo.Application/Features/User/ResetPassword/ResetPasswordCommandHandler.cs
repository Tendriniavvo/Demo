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
        var user = await repository.GetByEmailAsync(request.Email, ct);

        if (user is null)
        {
            throw new InvalidOperationException("Utilisateur introuvable.");
        }
        if(string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
        {
            throw new InvalidOperationException("Le mot de passe doit contenir au moins 8 caractères.");
        }

        var newHash = passwordHasher.Hash(request.NewPassword);
        user.ResetPassword(newHash);

        await repository.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
