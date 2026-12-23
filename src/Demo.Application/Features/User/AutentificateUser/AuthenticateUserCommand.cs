using MediatR;

namespace Demo.Application.Features.User.AuthenticateUser;

public record AuthenticateUserCommand(string Email, string Password) : IRequest<AuthenticateUserResponse>;