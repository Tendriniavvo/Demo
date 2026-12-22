using Demo.Domain.Common;
using Demo.Domain.Entity;
using MediatR;

namespace Demo.Application.Features.User.Queries.GetAllUsers;

public record GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>
{
    public TriParameters triParameters { get; set; } = new();
}
