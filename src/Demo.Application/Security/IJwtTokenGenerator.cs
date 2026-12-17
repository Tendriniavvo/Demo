using Demo.Domain.Entity;

namespace Demo.Application.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}