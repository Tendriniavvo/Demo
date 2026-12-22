using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.User.Queries.GetUserById;

public class GetUserByIdQueryHandler(IUserRepository repository) : IRequestHandler<GetUserByIdQuery, UserDto?>
{
	public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken ct)
	{
		var user = await repository.GetByIdAsync(request.Id, ct);
		if (user is null)
		{
			return null;
		}
		return new UserDto(user.Id,user.Nom, user.Prenom, user.Email,user.Role);
	}
}