using Demo.Application.Features.Ingredient;
using Demo.Application.Features.Ingredient.Commands.CreateIngredient;
using Demo.Application.Features.Ingredient.Commands.DeleteIngredient;
using Demo.Application.Features.Ingredient.Commands.UpdateIngredient;
using Demo.Application.Features.Ingredient.Queries.GetAllIngredients;
using Demo.Application.Features.Ingredient.Queries.GetIngredientById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IngredientDto>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllIngredientsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetIngredientByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientDto>> Create([FromBody] CreateIngredientCommand command, CancellationToken ct)
    {
        var created = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> Update(Guid id, [FromBody] UpdateIngredientRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdateIngredientCommand(id, request.Nom, request.Prix, request.Type), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteIngredientCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}

public record UpdateIngredientRequest(string Nom, double Prix, string Type);
