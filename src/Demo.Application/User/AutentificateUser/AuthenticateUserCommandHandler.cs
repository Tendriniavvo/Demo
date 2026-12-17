namespace Demo.Application.User.AuthenticateUser;
using Demo.Application.Security;
using MediatR;

public class AuthenticateUserCommandHandler (IAuthService authService): IRequestHandler<AuthenticateUserCommand , AuthenticateUserDto>
{
    public async Task<AuthenticateUserDto> Handle(AuthenticateUserCommand request , CancellationToken ct =  default)
    {
        var token = await authService.ValidateUserAsync(request.Email, request.Password);
        return new AuthenticateUserDto(token);
    })
}