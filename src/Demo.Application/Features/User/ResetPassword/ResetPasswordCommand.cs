using MediatR;

namespace Demo.Application.Features.User.ResetPassword;

public record ResetPasswordCommand(string Token, string NewPassword) : IRequest<Unit>;
