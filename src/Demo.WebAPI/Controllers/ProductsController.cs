using Demo.Application.Features.Product.Commands.Create;
using Demo.Application.Features.Product.Commands.Delete;
using Demo.Application.Features.Product.Commands.Update;
using Demo.Application.Features.Product.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var products = await mediator.Send(new GetAllProductQuery(), ct);
        return Ok(new { success = true, data = products });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken ct)
    {
        var createdProduct = await mediator.Send(command, ct);
        return CreatedAtAction(
            nameof(GetAll),
            new { id = createdProduct.Id },
            new { success = true, message = "Produit créé avec succès.", data = createdProduct });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command, CancellationToken ct)
    {
        if (id != command.Id)
        {
            return BadRequest(new { success = false, message = "L'identifiant ne correspond pas." });
        }
        var updatedProduct = await mediator.Send(command, ct);
        return updatedProduct is null
            ? NotFound(new { success = false, message = "Produit introuvable." })
            : Ok(new { success = true, message = "Produit mis à jour avec succès.", data = updatedProduct });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteProductCommand(id), ct);
        return deleted
            ? Ok(new { success = true, message = "Produit supprimé avec succès." })
            : NotFound(new { success = false, message = "Produit introuvable." });
    }
}