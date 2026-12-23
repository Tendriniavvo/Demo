using Demo.Application.Features.Ingredient.Commands.Create;
using Demo.Application.Features.Ingredient.Commands.Delete;
using Demo.Application.Features.Ingredient.Commands.Update;
using Demo.Application.Features.Ingredient.Queries.GetAll;
using Demo.Application.Features.Ingredient.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllIngredientsQuery(), ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetIngredientByIdQuery(id), ct);
        return result is null
            ? NotFound(new { success = false, message = "Ingrédient introuvable." })
            : Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIngredientCommand command, CancellationToken ct)
    {
        var created = await mediator.Send(command, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            new { success = true, message = "Ingrédient créé avec succès.", data = created });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateIngredientRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdateIngredientCommand(id, request.Nom, request.Prix, request.Type), ct);
        return updated is null
            ? NotFound(new { success = false, message = "Ingrédient introuvable." })
            : Ok(new { success = true, message = "Ingrédient mis à jour avec succès.", data = updated });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteIngredientCommand(id), ct);
        return deleted
            ? Ok(new { success = true, message = "Ingrédient supprimé avec succès." })
            : NotFound(new { success = false, message = "Ingrédient introuvable." });
    }
}
