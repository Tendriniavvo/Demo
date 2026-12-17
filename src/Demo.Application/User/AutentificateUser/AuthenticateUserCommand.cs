namespace Demo.Application.User.AuthenticateUser;

public record AuthenticateUserCommand(string Email, string Password) : ICommand<AuthenticateUserDto>;