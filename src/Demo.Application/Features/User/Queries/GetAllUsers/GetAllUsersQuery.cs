using MediatR;

namespace Demo.Application.Features.User.Queries.GetAllUsers;

public record GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>;
