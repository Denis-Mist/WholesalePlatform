using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WholesalePlatform.Infrastructure.Authentication
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission) => Permission = permission;
    }

    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private const string Prefix = "Permission:";
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PermissionHandler> _logger;

        public PermissionHandler(IServiceScopeFactory scopeFactory, ILogger<PermissionHandler> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var requiredPermission = requirement.Permission.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)
                ? requirement.Permission.Substring(Prefix.Length)
                : requirement.Permission;

            var sub = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                   ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (sub is null || !Guid.TryParse(sub, out var userId))
            {
                _logger.LogWarning("[PermissionHandler] No valid sub claim found. Claims: {Claims}",
                    string.Join(", ", context.User.Claims.Select(c => $"{c.Type}={c.Value}")));
                context.Fail();
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var userPermissions = await db.UserPermissions
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(up => up.UserId == userId && !up.IsDeleted)
                .Include(up => up.Permission)
                .Select(up => up.Permission.Name)
                .ToListAsync();

            var hasPermission = userPermissions.Contains(requiredPermission, StringComparer.OrdinalIgnoreCase);

            _logger.LogInformation("[PermissionHandler] User={UserId} Required={Permission} UserPermissions=[{Perms}] Result={Result}",
                userId, requiredPermission, string.Join(", ", userPermissions), hasPermission ? "ALLOW" : "DENY");

            if (hasPermission)
                context.Succeed(requirement);
            else
                context.Fail();
        }
    }
}
