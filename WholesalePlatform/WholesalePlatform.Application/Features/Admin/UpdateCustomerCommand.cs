using MediatR;
using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;

namespace WholesalePlatform.Application.Features.Admin;

public record UpdateCustomerCommand(
    Guid CustomerId,
    string Name,
    string LegalAddress,
    IReadOnlyList<string> PermissionNames) : IRequest;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand>
{
    private readonly IUnitOfWork _uow;

    public UpdateCustomerHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var user = await _uow.Repository<User>().GetByIdAsync(request.CustomerId);
        if (user is null) throw new KeyNotFoundException("Customer not found");
        if (user.Type != UserType.Customer) throw new InvalidOperationException("User is not a customer");

        user.Name = request.Name.Trim();
        user.LegalAddress = request.LegalAddress.Trim();
        _uow.Repository<User>().Update(user);

        // Replace permissions set
        var existing = await _uow.Repository<UserPermission>()
            .GetAll()
            .Where(x => x.UserId == user.Id)
            .ToListAsync(cancellationToken);

        foreach (var up in existing) _uow.Repository<UserPermission>().Delete(up);

        var permissions = await _uow.Repository<Permission>()
            .GetAll()
            .Where(p => request.PermissionNames.Contains(p.Name))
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
    }
}

