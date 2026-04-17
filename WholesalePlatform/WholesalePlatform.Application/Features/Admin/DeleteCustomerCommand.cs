using MediatR;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;

namespace WholesalePlatform.Application.Features.Admin;

public record DeleteCustomerCommand(Guid CustomerId) : IRequest;

public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand>
{
    private readonly IUnitOfWork _uow;
    public DeleteCustomerHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var user = await _uow.Repository<User>().GetByIdAsync(request.CustomerId);
        if (user is null) throw new KeyNotFoundException("Customer not found");
        if (user.Type != UserType.Customer) throw new InvalidOperationException("User is not a customer");

        _uow.Repository<User>().Delete(user);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}

