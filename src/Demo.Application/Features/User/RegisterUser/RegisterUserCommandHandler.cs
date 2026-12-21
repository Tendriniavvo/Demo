using Demo.Application.Security;
using Demo.Domain.Interface;
using MediatR;
using UserEntity = Demo.Domain.Entity.User;

namespace Demo.Application.Features.User.RegisterUser;

public class RegisterUserCommandHandler(
    IUserRepository repository,
    IPasswordHasher passwordHasher,
    IUnitOfWork uow) : IRequestHandler<RegisterUserCommand, Guid>
{
    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken ct)
    {
        var existingUser = await repository.GetByEmailAsync(request.Email, ct);

        if (existingUser is not null)
        {
            throw new InvalidOperationException($"Un utilisateur avec l'email '{request.Email}' existe déjà.");
        }

        if(string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            throw new InvalidOperationException("Le mot de passe doit contenir au moins 8 caractères.");
        }

        var hash = passwordHasher.Hash(request.Password);
        var user = UserEntity.Create(request.Nom, request.Prenom, request.Email, hash, request.Role);

        await repository.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return user.Id;
    }
}