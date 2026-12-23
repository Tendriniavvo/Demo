using Demo.Application.Features.Ingredient;
using Demo.Application.Features.Ingredient.Commands.Create;
using Demo.Application.Features.Ingredient.Commands.Delete;
using Demo.Application.Features.Ingredient.Commands.Update;
using Demo.Application.Features.Ingredient.Queries.GetAll;
using Demo.Application.Features.Ingredient.Queries.GetById;
using Demo.WebAPI.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<IngredientResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllIngredientsQuery(), ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<IngredientResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetIngredientByIdQuery(id), ct);
        return result is null
            ? NotFound(ApiResponse.Fail<IngredientResponse>("Ingrédient introuvable."))
            : Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<IngredientResponse>>> Create([FromBody] CreateIngredientCommand command, CancellationToken ct)
    {
        var created = await mediator.Send(command, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse.Ok(created, "Ingrédient créé avec succès."));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<IngredientResponse>>> Update(Guid id, [FromBody] UpdateIngredientRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdateIngredientCommand(id, request.Nom, request.Prix, request.Type), ct);
        return updated is null
            ? NotFound(ApiResponse.Fail<IngredientResponse>("Ingrédient introuvable."))
            : Ok(ApiResponse.Ok(updated, "Ingrédient mis à jour avec succès."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteIngredientCommand(id), ct);
        return deleted
            ? Ok(ApiResponse.Ok("Ingrédient supprimé avec succès."))
            : NotFound(ApiResponse.Fail("Ingrédient introuvable."));
    }
}

public record UpdateIngredientRequest(string Nom, double Prix, string Type);
