using UserEntity = Demo.Domain.Entity.User;

namespace Demo.Application.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(UserEntity user);
}