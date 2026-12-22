using MediatR;

namespace Demo.Application.Features.User.Queries.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;