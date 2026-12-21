using MediatR;

namespace Demo.Application.User.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<Unit>;
