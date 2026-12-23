using Demo.Domain.Common;
using Demo.Domain.Entity;
using MediatR;

namespace Demo.Application.Features.User.Queries.GetAll;

public record GetAllUsersQuery : IRequest<IReadOnlyList<UserResponse>>
{
    public TriParameters triParameters { get; set; } = new();
}
