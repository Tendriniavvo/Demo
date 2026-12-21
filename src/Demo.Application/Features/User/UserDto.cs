namespace Demo.Application.Features.User;

public record UserDto(Guid Id, string Nom, string Prenom, string Email, string Role);