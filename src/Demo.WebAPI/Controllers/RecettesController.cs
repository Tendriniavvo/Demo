using Demo.Application.Features.Recette.Commands.Create;
using Demo.Application.Features.Recette.Commands.Delete;
using Demo.Application.Features.Recette.Commands.Update;
using Demo.Application.Features.Recette.Queries.GetAll;
using Demo.Application.Features.Recette.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecettesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllRecetteQuery(), ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRecetteByIdQuery(id), ct);
        return result is null
            ? NotFound(new { success = false, message = "Recette introuvable." })
            : Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRecetteCommand recette, CancellationToken ct)
    {
        var created = await mediator.Send(recette, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            new { success = true, message = "Recette créée avec succès.", data = created });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRecetteRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdateRecetteCommand(id, request.PlatId, request.IngredientId, request.Instruction), ct);
        return updated is null
            ? NotFound(new { success = false, message = "Recette introuvable." })
            : Ok(new { success = true, message = "Recette mise à jour avec succès.", data = updated });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteRecetteCommand(id), ct);
        return deleted
            ? Ok(new { success = true, message = "Recette supprimée avec succès." })
            : NotFound(new { success = false, message = "Recette introuvable." });
    }
}