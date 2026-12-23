using Demo.Application.Security;
using MediatR;

namespace Demo.Application.Features.User.AuthenticateUser;

public class AuthenticateUserCommandHandler(IAuthService authService) : IRequestHandler<AuthenticateUserCommand, AuthenticateUserResponse>
{
    public async Task<AuthenticateUserResponse> Handle(AuthenticateUserCommand request, CancellationToken ct)
    {
        var token = await authService.ValidateUserAsync(request.Email, request.Password, ct);
        return new AuthenticateUserResponse(token);
    }
}