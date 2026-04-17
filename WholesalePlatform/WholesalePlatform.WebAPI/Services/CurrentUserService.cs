using System.Security.Claims;
using WholesalePlatform.Application.Common.Interfaces;

namespace WholesalePlatform.WebAPI.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _http;

    public CurrentUserService(IHttpContextAccessor http) => _http = http;

    public Guid? UserId
    {
        get
        {
            var ctx = _http.HttpContext;
            if (ctx?.User?.Identity?.IsAuthenticated != true) return null;

            var sub =
                ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                ctx.User.FindFirstValue("sub") ??
                ctx.User.FindFirstValue(ClaimTypes.Name);

            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? Email
    {
        get
        {
            var ctx = _http.HttpContext;
            if (ctx?.User?.Identity?.IsAuthenticated != true) return null;
            return ctx.User.FindFirstValue(ClaimTypes.Email) ?? ctx.User.FindFirstValue("email");
        }
    }

    public string? UserType
    {
        get
        {
            var ctx = _http.HttpContext;
            if (ctx?.User?.Identity?.IsAuthenticated != true) return null;
            return ctx.User.FindFirstValue("userType");
        }
    }
}

