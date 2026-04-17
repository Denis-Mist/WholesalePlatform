using MediatR;
using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;

namespace WholesalePlatform.Application.Features.Admin;

public record RegisterCustomerCommand(
    string Email,
    string Name,
    string LegalAddress,
    IReadOnlyList<string>? PermissionNames) : IRequest<Guid>;

public class RegisterCustomerHandler : IRequestHandler<RegisterCustomerCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IEmailSender _email;

    private static readonly string[] DefaultCustomerPermissions =
    [
        "Products.View",
        "Orders.Create",
        "Orders.ViewOwn",
        "Orders.CancelOwn"
    ];

    public RegisterCustomerHandler(IUnitOfWork uow, IPasswordService passwords, IEmailSender email)
    {
        _uow = uow;
        _passwords = passwords;
        _email = email;
    }

    public async Task<Guid> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _uow.Repository<User>()
            .GetAll()
            .AnyAsync(x => x.Email.ToLower() == email, cancellationToken);
        if (exists) throw new InvalidOperationException("User already exists");

        var password = _passwords.GenerateRandomPassword();
        var user = new User
        {
            Email = email,
            Name = request.Name.Trim(),
            LegalAddress = request.LegalAddress.Trim(),
            Type = UserType.Customer,
            PasswordHash = _passwords.HashPassword(password),
        };

        _uow.Repository<User>().Add(user);

        // null means "use defaults"; empty list means "no permissions"
        var requestedPermissions = request.PermissionNames ?? DefaultCustomerPermissions;
        var requestedSet = requestedPermissions.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var permissions = await _uow.Repository<Permission>()
            .GetAll()
            .Where(p => requestedSet.Contains(p.Name))
            .ToListAsync(cancellationToken);

        foreach (var p in permissions)
        {
            _uow.Repository<UserPermission>().Add(new UserPermission
            {
                UserId = user.Id,
                PermissionId = p.Id
            });
        }

        await _uow.SaveChangesAsync(cancellationToken);

        await _email.SendAsync(
            user.Email,
            "WholesalePlatform: данные для входа",
            $"Ваш логин: {user.Email}\nВаш пароль: {password}\n",
            cancellationToken);

        return user.Id;
    }
}

