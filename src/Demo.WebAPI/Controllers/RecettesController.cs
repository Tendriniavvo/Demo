using Demo.Application.Features.Recette;
using Demo.Application.Features.Recette.Commands.Create;
using Demo.Application.Features.Recette.Commands.Delete;
using Demo.Application.Features.Recette.Commands.Update;
using Demo.Application.Features.Recette.Queries.GetAll;
using Demo.Application.Features.Recette.Queries.GetById;
using Demo.WebAPI.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecettesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<RecetteResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllRecetteQuery(), ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<RecetteResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRecetteByIdQuery(id), ct);
        return result is null
            ? NotFound(ApiResponse.Fail<RecetteResponse>("Recette introuvable."))
            : Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RecetteResponse>>> Create([FromBody] CreateRecetteCommand recette, CancellationToken ct)
    {
        var created = await mediator.Send(recette, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse.Ok(created, "Recette créée avec succès."));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<RecetteResponse>>> Update(Guid id, [FromBody] UpdateRecetteRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdateRecetteCommand(id, request.PlatId, request.IngredientId, request.Instruction), ct);
        return updated is null
            ? NotFound(ApiResponse.Fail<RecetteResponse>("Recette introuvable."))
            : Ok(ApiResponse.Ok(updated, "Recette mise à jour avec succès."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteRecetteCommand(id), ct);
        return deleted
            ? Ok(ApiResponse.Ok("Recette supprimée avec succès."))
            : NotFound(ApiResponse.Fail("Recette introuvable."));
    }
}

public record UpdateRecetteRequest(Guid PlatId, Guid IngredientId, string Instruction);