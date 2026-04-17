using MediatR;
using Microsoft.AspNetCore.Mvc;
using WholesalePlatform.Application.DTOs.Auth;
using WholesalePlatform.Application.Features.Auth;

namespace WholesalePlatform.WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginCommand(request.Email, request.Password), ct);
        return Ok(result);
    }
}

public record LoginRequest(string Email, string Password);

