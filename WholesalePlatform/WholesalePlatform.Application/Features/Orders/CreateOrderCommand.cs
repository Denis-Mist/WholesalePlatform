using MediatR;
using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;

namespace WholesalePlatform.Application.Features.Orders;

public record CreateOrderItemRequest(Guid ProductId, int Quantity);
public record CreateOrderCommand(Guid CustomerId, IReadOnlyList<CreateOrderItemRequest> Items) : IRequest<Guid>;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    public CreateOrderHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0) throw new InvalidOperationException("Order must contain items");

        var productIds = request.Items.Select(x => x.ProductId).Distinct().ToList();
        var products = await _uow.Repository<Product>()
            .GetAll()
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        if (products.Count != productIds.Count) throw new KeyNotFoundException("Some products not found");

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0) throw new InvalidOperationException("Quantity must be positive");
            var product = products.First(p => p.Id == item.ProductId);
            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Not enough stock for product '{product.Name}'");
        }

        // Reserve stock immediately for New orders
        foreach (var item in request.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            product.StockQuantity -= item.Quantity;
            _uow.Repository<Product>().Update(product);
        }

        decimal total = 0m;
        var orderItems = new List<OrderItem>();
        foreach (var item in request.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            var oi = new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                PriceAtMoment = product.Price
            };
            total += oi.PriceAtMoment * oi.Quantity;
            orderItems.Add(oi);
        }

        var order = new Order
        {
            CustomerId = request.CustomerId,
            Status = OrderStatus.New,
            TotalPrice = total,
            Items = orderItems
        };
        _uow.Repository<Order>().Add(order);

        await _uow.SaveChangesAsync(cancellationToken);
        return order.Id;
    }
}

