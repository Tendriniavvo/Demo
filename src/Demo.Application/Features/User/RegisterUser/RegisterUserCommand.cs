using MediatR;

namespace Demo.Application.Features.User.RegisterUser;

public record RegisterUserCommand(string Nom, string Prenom, string Email, string Password, string Role) : IRequest<Guid>;