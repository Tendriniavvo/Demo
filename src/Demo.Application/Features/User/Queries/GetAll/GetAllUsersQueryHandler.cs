using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Features.User.Queries.GetAll;

public class GetAllUsersQueryHandler(IUserRepository repository)
    : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserResponse>>
{
    public async Task<IReadOnlyList<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        var users = await repository.GetAllAsync(request.triParameters,ct);

        return users
            .Select(u => new UserResponse(u.Id, u.Nom, u.Prenom, u.Email, u.Role))
            .ToList();
    }
}
