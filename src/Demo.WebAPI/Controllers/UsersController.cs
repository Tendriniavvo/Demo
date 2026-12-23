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
    public async Task<IActionResult> GetAll([FromQuery] TriParameters triParameters, CancellationToken ct)
    {
        var users = await mediator.Send(new GetAllUsersQuery { triParameters = triParameters }, ct);
        return Ok(new { success = true, data = users });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var user = await mediator.Send(new GetUserByIdQuery(id), ct);
        return user is null
            ? NotFound(new { success = false, message = "Utilisateur introuvable." })
            : Ok(new { success = true, data = user });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken ct)
    {
        try
        {
            var userId = await mediator.Send(command, ct);
            return CreatedAtAction(
                nameof(GetById),
                new { id = userId },
                new { success = true, message = "Utilisateur créé avec succès.", data = userId });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthenticateUserCommand command, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(command, ct);
            return Ok(new { success = true, message = "Connexion réussie.", data = result });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Ok(new { success = true, message = "Si cet email existe, un mot de passe temporaire a été envoyé." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        try
        {
            await mediator.Send(command, ct);
            return Ok(new { success = true, message = "Mot de passe réinitialisé avec succès." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}
