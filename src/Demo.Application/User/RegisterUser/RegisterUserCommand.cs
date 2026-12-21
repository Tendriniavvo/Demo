using MediatR;

namespace Demo.Application.User.RegisterUser;

public record RegisterUserCommand(string Nom, string Prenom, string Email, string Password, string Role) : IRequest<Guid>;