using MediatR;
using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Application.DTOs.Orders;
using WholesalePlatform.Domain.Entities;

namespace WholesalePlatform.Application.Features.Orders;

public record GetMyOrdersQuery(Guid CustomerId) : IRequest<IReadOnlyList<OrderDto>>;

public class GetMyOrdersHandler : IRequestHandler<GetMyOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly IUnitOfWork _uow;
    public GetMyOrdersHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _uow.Repository<Order>()
            .GetAll()
            .Where(o => o.CustomerId == request.CustomerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        var orderIds = orders.Select(o => o.Id).ToList();

        var items = await _uow.Repository<OrderItem>()
            .GetAll()
            .Where(i => orderIds.Contains(i.OrderId))
            .Include(i => i.Product)
            .ToListAsync(cancellationToken);

        return orders.Select(o => new OrderDto(
            o.Id,
            o.Status.ToString(),
            o.TotalPrice,
            o.CreatedAt,
            items.Where(i => i.OrderId == o.Id)
                .Select(i => new OrderItemDto(i.ProductId, i.Product.Name, i.Quantity, i.PriceAtMoment))
                .ToList()
        )).ToList();
    }
}

