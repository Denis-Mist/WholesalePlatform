using MediatR;
using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;

namespace WholesalePlatform.Application.Features.Orders;

public record CancelOrderCommand(Guid CustomerId, Guid OrderId) : IRequest;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly IUnitOfWork _uow;
    public CancelOrderHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _uow.Repository<Order>().GetByIdAsync(request.OrderId);
        if (order is null) throw new KeyNotFoundException("Order not found");
        if (order.CustomerId != request.CustomerId) throw new UnauthorizedAccessException("Not your order");
        if (order.Status == OrderStatus.Paid) throw new InvalidOperationException("Paid order cannot be cancelled");
        if (order.Status == OrderStatus.Cancelled) return;

        var items = await _uow.Repository<OrderItem>()
            .GetAll()
            .Where(i => i.OrderId == order.Id)
            .ToListAsync(cancellationToken);

        // restore stock
        var productIds = items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _uow.Repository<Product>()
            .GetAll()
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            product.StockQuantity += item.Quantity;
            _uow.Repository<Product>().Update(product);
        }

        order.Status = OrderStatus.Cancelled;
        _uow.Repository<Order>().Update(order);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}

