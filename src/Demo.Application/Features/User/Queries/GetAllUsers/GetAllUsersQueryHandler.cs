using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.User.Queries.GetAllUsers;

public class GetAllUsersQueryHandler(IUserRepository repository)
    : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        var users = await repository.GetAllAsync(request.triParameters,ct);

        return users
            .Select(u => new UserDto(u.Id, u.Nom, u.Prenom, u.Email, u.Role))
            .ToList();
    }
}
