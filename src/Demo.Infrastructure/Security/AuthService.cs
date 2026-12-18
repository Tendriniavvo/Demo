using Demo.Application.Security;
using Demo.Domain.Entity;
using Demo.Domain.Interface;

namespace Demo.Infrastructure.Security;

public class AuthService (IUserRepository userRepository , IPasswordHasher passwordHasher ,IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
    public async Task<string> ValidateUserAsync(string email, string password)
    {
        var user = await userRepository.GetByEmailAsync(email);

        if(user is null || !passwordHasher.Verify(password, user.HashPassword))
            throw new Exception("Invalid credentials");

        return jwtTokenGenerator.GenerateToken(user);
    }
}