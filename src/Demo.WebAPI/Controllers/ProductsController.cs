using Demo.Application.Features.Product;
using Demo.Domain.Common;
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
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll( CancellationToken ct)
    {
        var products = await mediator.Send(new GetAllProductQuery(), ct);
        return Ok(products);
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductCommand command, CancellationToken ct)
    {
        var createdProduct = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetAll), new { id = createdProduct.Id }, createdProduct);
    }


    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Update(Guid id, [FromBody] UpdateProductCommand command, CancellationToken ct)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }
        var updatedProduct = await mediator.Send(command, ct);
        return updatedProduct is null ? NotFound() : Ok(updatedProduct);
    }


    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteProductCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}