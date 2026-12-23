using MediatR;

namespace Demo.Application.Features.User.Queries.GetById;

public record GetUserByIdQuery(Guid Id) : IRequest<UserResponse?>;