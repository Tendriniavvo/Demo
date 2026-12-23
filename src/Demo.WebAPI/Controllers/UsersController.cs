using Demo.Application.Features.User;
using Demo.Domain.Common;
using Demo.Application.Features.User.AuthenticateUser;
using Demo.Application.Features.User.ForgotPassword;
using Demo.Application.Features.User.Queries.GetAll;
using Demo.Application.Features.User.Queries.GetById;
using Demo.Application.Features.User.RegisterUser;
using Demo.Application.Features.User.ResetPassword;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll([FromQuery] TriParameters triParameters,CancellationToken ct)
    {
        var users = await mediator.Send(new GetAllUsersQuery { triParameters = triParameters }, ct);
        return Ok(users);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken ct)
    {
        var user = await mediator.Send(new GetUserByIdQuery(id), ct);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost("register")]
    public async Task<ActionResult<object>> Register([FromBody] RegisterUserCommand command, CancellationToken ct)
    {
        try
        {
            var userId = await mediator.Send(command, ct);
            return Created(string.Empty, new { Id = userId });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { Message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthenticateUserResponse>> Login([FromBody] AuthenticateUserCommand command, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(command, ct);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { Message = ex.Message });
        }
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Ok(new { Message = "Si cet email existe, un mot de passe temporaire a été envoyé." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        try
        {
            await mediator.Send(command, ct);
            return Ok(new { Message = "Mot de passe réinitialisé avec succès." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
