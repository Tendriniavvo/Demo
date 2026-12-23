namespace Demo.Application.Features.User;

public record UserResponse(Guid Id, string Nom, string Prenom, string Email, string Role);