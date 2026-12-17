namespace Demo.Domain.Interface;
using Demo.Domain.Entity;

public interface IUserRepository
{
    Task<User> GetByEmailAsync(string email);

    Task TaskAsync(User user);
}