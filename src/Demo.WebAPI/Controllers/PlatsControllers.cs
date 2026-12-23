using Demo.Application.Features.Plat;
using Demo.Domain.Common;
using Demo.Application.Features.Plat.Commands.Create;
using Demo.Application.Features.Plat.Commands.Delete;
using Demo.Application.Features.Plat.Commands.Update;
using Demo.Application.Features.Plat.Queries.GetAll;
using Demo.Application.Features.Plat.Queries.GetById;
using Demo.Application.Features.Plat.Queries.GetTries;
using Demo.WebAPI.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlatsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PlatResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllPlatQuery(), ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PlatResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatByIdQuery(id), ct);
        return result is null
            ? NotFound(ApiResponse.Fail<PlatResponse>("Plat introuvable."))
            : Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PlatResponse>>> Create([FromBody] CreatePlatCommand plat, CancellationToken ct)
    {
        var created = await mediator.Send(plat, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse.Ok(created, "Plat créé avec succès."));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PlatResponse>>> Update(Guid id, [FromBody] UpdatePlatRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdatePlatCommand(id, request.Nom, request.Prix, request.Info), ct);
        return updated is null
            ? NotFound(ApiResponse.Fail<PlatResponse>("Plat introuvable."))
            : Ok(ApiResponse.Ok(updated, "Plat mis à jour avec succès."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeletePlatCommand(id), ct);
        return deleted
            ? Ok(ApiResponse.Ok("Plat supprimé avec succès."))
            : NotFound(ApiResponse.Fail("Plat introuvable."));
    }

    [HttpGet("tries")]
    public async Task<ActionResult<ApiResponse<List<PlatResponse>>>> GetTries([FromQuery] TriParameters triParameters, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatTriesQuery { triParameters = triParameters }, ct);
        return Ok(ApiResponse.Ok(result));
    }
}

public record UpdatePlatRequest(string Nom, double Prix, string Info);