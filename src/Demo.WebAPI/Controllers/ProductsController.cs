using Demo.Application.Features.Product;
using Demo.Domain.Common;
using Demo.Application.Features.Product.Commands.Create;
using Demo.Application.Features.Product.Commands.Delete;
using Demo.Application.Features.Product.Commands.Update;
using Demo.Application.Features.Product.Queries.GetAll;
using Demo.WebAPI.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductResponse>>>> GetAll(CancellationToken ct)
    {
        var products = await mediator.Send(new GetAllProductQuery(), ct);
        return Ok(ApiResponse.Ok(products));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> Create([FromBody] CreateProductCommand command, CancellationToken ct)
    {
        var createdProduct = await mediator.Send(command, ct);
        return CreatedAtAction(
            nameof(GetAll),
            new { id = createdProduct.Id },
            ApiResponse.Ok(createdProduct, "Produit créé avec succès."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> Update(Guid id, [FromBody] UpdateProductCommand command, CancellationToken ct)
    {
        if (id != command.Id)
        {
            return BadRequest(ApiResponse.Fail<ProductResponse>("L'identifiant ne correspond pas."));
        }
        var updatedProduct = await mediator.Send(command, ct);
        return updatedProduct is null
            ? NotFound(ApiResponse.Fail<ProductResponse>("Produit introuvable."))
            : Ok(ApiResponse.Ok(updatedProduct, "Produit mis à jour avec succès."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteProductCommand(id), ct);
        return deleted
            ? Ok(ApiResponse.Ok("Produit supprimé avec succès."))
            : NotFound(ApiResponse.Fail("Produit introuvable."));
    }
}