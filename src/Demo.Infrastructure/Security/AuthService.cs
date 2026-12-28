using Demo.Application.Security;
using Demo.Domain.Interface;

namespace Demo.Infrastructure.Security;

public class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
    public async Task<string> ValidateUserAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await userRepository.GetByEmailAsync(email, ct);

        if (user is null || !passwordHasher.Verify(password, user.HashPassword))
            throw new UnauthorizedAccessException("Email ou mot de passe invalide.");

        return jwtTokenGenerator.GenerateToken(user);
    }
}                            