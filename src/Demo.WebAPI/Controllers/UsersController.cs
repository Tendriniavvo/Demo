using Demo.Application.Features.User;
using Demo.Domain.Common;
using Demo.Application.Features.User.AuthenticateUser;
using Demo.Application.Features.User.ForgotPassword;
using Demo.Application.Features.User.Queries.GetAll;
using Demo.Application.Features.User.Queries.GetById;
using Demo.Application.Features.User.RegisterUser;
using Demo.Application.Features.User.ResetPassword;
using Demo.WebAPI.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserResponse>>>> GetAll([FromQuery] TriParameters triParameters, CancellationToken ct)
    {
        var users = await mediator.Send(new GetAllUsersQuery { triParameters = triParameters }, ct);
        return Ok(ApiResponse.Ok(users));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var user = await mediator.Send(new GetUserByIdQuery(id), ct);
        return user is null
            ? NotFound(ApiResponse.Fail<UserResponse>("Utilisateur introuvable."))
            : Ok(ApiResponse.Ok(user));
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<Guid>>> Register([FromBody] RegisterUserCommand command, CancellationToken ct)
    {
        try
        {
            var userId = await mediator.Send(command, ct);
            return CreatedAtAction(
                nameof(GetById),
                new { id = userId },
                ApiResponse.Ok(userId, "Utilisateur créé avec succès."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse.Fail<Guid>(ex.Message));
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthenticateUserResponse>>> Login([FromBody] AuthenticateUserCommand command, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(command, ct);
            return Ok(ApiResponse.Ok(result, "Connexion réussie."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse.Fail<AuthenticateUserResponse>(ex.Message));
        }
    }

    [HttpPost("forgot-password")]
    public async Task<ActionResult<ApiResponse<object>>> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Ok(ApiResponse.Ok("Si cet email existe, un mot de passe temporaire a été envoyé."));
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<ApiResponse<object>>> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        try
        {
            await mediator.Send(command, ct);
            return Ok(ApiResponse.Ok("Mot de passe réinitialisé avec succès."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse.Fail(ex.Message));
        }
    }
}
