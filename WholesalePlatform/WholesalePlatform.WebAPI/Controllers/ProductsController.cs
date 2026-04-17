using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WholesalePlatform.Application.Common.Security;
using WholesalePlatform.Application.DTOs;
using WholesalePlatform.Application.Features.Products;

namespace WholesalePlatform.WebAPI.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProductsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize(Policy = Permissions.Products.View)]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetProductsQuery(), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateProductCommand(request.Name, request.Price, request.StockQuantity), ct);
        return Ok(id);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        await _mediator.Send(new UpdateProductCommand(id, request.Name, request.Price, request.StockQuantity), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteProductCommand(id), ct);
        return NoContent();
    }
}

public record CreateProductRequest(string Name, decimal Price, int StockQuantity);
public record UpdateProductRequest(string Name, decimal Price, int StockQuantity);

