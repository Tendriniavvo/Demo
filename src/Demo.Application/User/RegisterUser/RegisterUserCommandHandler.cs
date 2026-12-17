using Demo.Application.Security;
using Demo.Domain.Entity;
using Demo.Domain.Interface;
using MediatR;
using UserEntity = Demo.Domain.Entity.User;


namespace Demo.Application.User.RegisterUser;

public class RegisterUserCommandHandler(IUserRepository _repository , IPassWordHasher _passwordHasher) : IRequestHandler<RegisterUserCommand, Guid>
{
    public async Task<Guid> Handle(RegisterUserCommand request , CancellationToken ct = default)
    {
        var hash = _passwordHasher.Hash(request.Password);
        var user = new UserEntity(request.Nom, request.Prenom, request.Email, hash, request.Role);

        await _repository.AddAsync(user, ct);
        return user.Id;
    }
}