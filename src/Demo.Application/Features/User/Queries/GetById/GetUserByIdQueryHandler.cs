using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.User.Queries.GetById;

public class GetUserByIdQueryHandler(IUserRepository repository) : IRequestHandler<GetUserByIdQuery, UserResponse?>
{
	public async Task<UserResponse?> Handle(GetUserByIdQuery request, CancellationToken ct)
	{
		var user = await repository.GetByIdAsync(request.Id, ct);
		if (user is null)
		{
			return null;
		}
		return new UserResponse(user.Id,user.Nom, user.Prenom, user.Email,user.Role);
	}
}