using MediatR;

namespace Demo.Application.User.Queries.GetAllUsers;

public record GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>;
