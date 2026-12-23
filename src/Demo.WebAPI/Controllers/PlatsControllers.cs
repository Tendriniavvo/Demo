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
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllPlatQuery(), ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatByIdQuery(id), ct);
        return result is null
            ? NotFound(new { success = false, message = "Plat introuvable." })
            : Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlatCommand plat, CancellationToken ct)
    {
        var created = await mediator.Send(plat, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            new { success = true, message = "Plat créé avec succès.", data = created });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlatRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdatePlatCommand(id, request.Nom, request.Prix, request.Info), ct);
        return updated is null
            ? NotFound(new { success = false, message = "Plat introuvable." })
            : Ok(new { success = true, message = "Plat mis à jour avec succès.", data = updated });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeletePlatCommand(id), ct);
        return deleted
            ? Ok(new { success = true, message = "Plat supprimé avec succès." })
            : NotFound(new { success = false, message = "Plat introuvable." });
    }

    [HttpGet("tries")]
    public async Task<IActionResult> GetTries([FromQuery] TriParameters triParameters, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatTriesQuery { triParameters = triParameters }, ct);
        return Ok(new { success = true, data = result });
    }
}