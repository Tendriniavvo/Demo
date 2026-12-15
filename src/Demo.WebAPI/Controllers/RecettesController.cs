using Demo.Application.Recette;
using Demo.Application.Recette.Commands.CreateRecette;
using Demo.Application.Recette.Commands.DeleteRecette;
using Demo.Application.Recette.Commands.UpdateRecette;
using Demo.Application.Recette.Queries.GetAllRecettes;
using Demo.Application.Recette.Queries.GetRecetteById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecettesController : ControllerBase
{
    private readonly ISender _sender;

    public RecettesController(ISender send)
    {
        _sender = send;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecetteDto>>> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetAllRecetteQuery(),ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RecetteDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetRecetteByIdQuery(id),ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<RecetteDto>> Create([FromBody] CreateRecetteCommand recette, CancellationToken ct)
    {
        var created = await _sender.Send(recette ,ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id}, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RecetteDto>> Update(Guid id, [FromBody] UpdateRecetteRequest request , CancellationToken ct)
    {
        var updated = await _sender.Send(new UpdateRecetteCommand(id, request.PlatId , request.IngredientId , request.Instruction));
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id , CancellationToken ct)
    {
        var deleted = await _sender.Send(new DeleteRecetteCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}

public record UpdateRecetteRequest(Guid PlatId , Guid IngredientId , string Instruction);