using Demo.Application.Features.User;
using Demo.Application.Features.User.AuthenticateUser;
using Demo.Application.Features.User.ForgotPassword;
using Demo.Application.Features.User.Queries.GetAllUsers;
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
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(CancellationToken ct)
    {
        var users = await mediator.Send(new GetAllUsersQuery(), ct);
        return Ok(users);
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
    public async Task<ActionResult<AuthenticateUserDto>> Login([FromBody] AuthenticateUserCommand command, CancellationToken ct)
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
        return Ok(new { Message = "Si cet email existe, un lien/token de réinitialisation a été envoyé." });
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
