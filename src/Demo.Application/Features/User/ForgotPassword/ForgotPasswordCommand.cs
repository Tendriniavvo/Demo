using MediatR;

namespace Demo.Application.Features.User.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<Unit>;
