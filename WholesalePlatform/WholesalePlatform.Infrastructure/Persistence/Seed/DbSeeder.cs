using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;

namespace WholesalePlatform.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IConfiguration config, IPasswordService passwords, CancellationToken ct = default)
    {
        var requiredPermissions = new[]
        {
            "Products.View",
            "Products.Create",
            "Products.Update",
            "Products.Delete",
            "Customers.Manage",
            "Orders.Create",
            "Orders.ViewOwn",
            "Orders.CancelOwn"
        };

        var existingPerms = await db.Permissions.AsNoTracking().Select(p => p.Name).ToListAsync(ct);
        var missing = requiredPermissions.Except(existingPerms).ToList();
        if (missing.Count > 0)
        {
            foreach (var name in missing)
                db.Permissions.Add(new Permission { Name = name });
            await db.SaveChangesAsync(ct);
        }

        var adminEntries = config.GetSection("AdminSeed").GetChildren().ToList();

        List<(string Email, string Password)> admins;

        if (adminEntries.Count > 0 && adminEntries[0].GetChildren().Any())
        {
            admins = adminEntries
                .Select(e => (
                    Email: (e["Email"] ?? "").Trim().ToLowerInvariant(),
                    Password: e["Password"] ?? "Admin12345!"))
                .Where(a => !string.IsNullOrWhiteSpace(a.Email))
                .ToList();
        }
        else
        {
            var singleEmail = (config["AdminSeed:Email"] ?? "").Trim().ToLowerInvariant();
            var singlePassword = config["AdminSeed:Password"] ?? "Admin12345!";
            admins = string.IsNullOrWhiteSpace(singleEmail)
                ? []
                : [(singleEmail, singlePassword)];
        }

        if (admins.Count == 0) return;

        var allPermissions = await db.Permissions.AsNoTracking().Select(p => new { p.Id, p.Name }).ToListAsync(ct);

        foreach (var (adminEmail, adminPassword) in admins)
        {
            var admin = await db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == adminEmail, ct);
            if (admin is null)
            {
                admin = new User
                {
                    Email = adminEmail,
                    Name = "Administrator",
                    Type = UserType.Admin,
                    PasswordHash = passwords.HashPassword(adminPassword)
                };
                db.Users.Add(admin);
                await db.SaveChangesAsync(ct);
            }

            var adminPermIds = await db.UserPermissions.AsNoTracking()
                .Where(x => x.UserId == admin.Id)
                .Select(x => x.PermissionId)
                .ToListAsync(ct);

            var missingAdminPerms = allPermissions.Where(p => !adminPermIds.Contains(p.Id)).ToList();
            if (missingAdminPerms.Count > 0)
            {
                foreach (var p in missingAdminPerms)
                    db.UserPermissions.Add(new UserPermission { UserId = admin.Id, PermissionId = p.Id });
                await db.SaveChangesAsync(ct);
            }
        }
    }
}

