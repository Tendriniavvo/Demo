using Demo.Application.Features.Plat;
using Demo.Domain.Common;
using Demo.Application.Features.Plat.Commands.Create;
using Demo.Application.Features.Plat.Commands.Delete;
using Demo.Application.Features.Plat.Commands.Update;
using Demo.Application.Features.Plat.Queries.GetAll;
using Demo.Application.Features.Plat.Queries.GetById;
using Demo.Application.Features.Plat.Queries.GetTries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlatsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PlatResponse>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllPlatQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PlatResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<PlatResponse>> Create([FromBody] CreatePlatCommand plat, CancellationToken ct)
    {
        var created = await mediator.Send(plat, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PlatResponse>> Update(Guid id, [FromBody] UpdatePlatRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdatePlatCommand(id, request.Nom, request.Prix, request.Info), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeletePlatCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("tries")]
    public async Task<IActionResult> GetTries([FromQuery] TriParameters triParameters, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatTriesQuery { triParameters = triParameters }, ct);
        return Ok(result);
    }

}

public record UpdatePlatRequest(string Nom, double Prix, string Info);