using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WholesalePlatform.Application.Common.Security;
using WholesalePlatform.Application.DTOs.Orders;
using WholesalePlatform.Application.Features.Orders;

namespace WholesalePlatform.WebAPI.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Policy = "CustomerOnly")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrdersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize(Policy = Permissions.Orders.Create)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var customerId = GetUserId();
        var id = await _mediator.Send(new CreateOrderCommand(customerId, request.Items), ct);
        return Ok(id);
    }

    [HttpGet("my")]
    [Authorize(Policy = Permissions.Orders.ViewOwn)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> MyOrders(CancellationToken ct)
    {
        var customerId = GetUserId();
        var result = await _mediator.Send(new GetMyOrdersQuery(customerId), ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = Permissions.Orders.CancelOwn)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var customerId = GetUserId();
        await _mediator.Send(new CancelOrderCommand(customerId, id), ct);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.Name);
        if (sub is null || !Guid.TryParse(sub, out var id)) throw new UnauthorizedAccessException("No user id in token");
        return id;
    }
}

public record CreateOrderRequest(IReadOnlyList<CreateOrderItemRequest> Items);

