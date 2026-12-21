using MediatR;

namespace Demo.Application.User.ResetPassword;

public record ResetPasswordCommand(string Token, string NewPassword) : IRequest<Unit>;
