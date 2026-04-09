using MediatR;
using Microsoft.AspNetCore.Mvc;
using CqrsApp.CQRS.Products.Queries.GetAllProducts;
using CqrsApp.CQRS.Products.Queries.GetProductById;
using CqrsApp.CQRS.Products.Commands.CreateProduct;
using CqrsApp.CQRS.Products.Commands.UpdateProduct;
using CqrsApp.CQRS.Products.Commands.DeleteProduct;
using CqrsApp.Models;

namespace CqrsApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductsQueryRequest());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetProductByIdQueryRequest(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var result = await _mediator.Send(new CreateProductCommandRequest(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var result = await _mediator.Send(new UpdateProductCommandRequest(id, dto));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _mediator.Send(new DeleteProductCommandRequest(id));
        return deleted ? NoContent() : NotFound();
    }
}
