using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WholesalePlatform.Application.Common.Security;
using WholesalePlatform.Application.Features.Admin;

namespace WholesalePlatform.WebAPI.Controllers;

[ApiController]
[Route("api/admin/customers")]
[Authorize(Policy = Permissions.Customers.Manage)]
public class AdminCustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    public AdminCustomersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Guid>> Register([FromBody] RegisterCustomerRequest request, CancellationToken ct)
    {
        var id = await _mediator.Send(new RegisterCustomerCommand(
            request.Email,
            request.Name,
            request.LegalAddress,
            request.PermissionNames), ct);
        return Ok(id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerRequest request, CancellationToken ct)
    {
        await _mediator.Send(new UpdateCustomerCommand(id, request.Name, request.LegalAddress, request.PermissionNames), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCustomerCommand(id), ct);
        return NoContent();
    }
}

public record RegisterCustomerRequest(string Email, string Name, string LegalAddress, IReadOnlyList<string>? PermissionNames);
public record UpdateCustomerRequest(string Name, string LegalAddress, IReadOnlyList<string> PermissionNames);

