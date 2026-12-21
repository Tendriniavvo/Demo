using MediatR;

namespace Demo.Application.Features.User.ResetPassword;

public record ResetPasswordCommand(string Email, string NewPassword) : IRequest<Unit>;
