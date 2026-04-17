namespace WholesalePlatform.Application.DTOs.Orders;

public record OrderItemDto(Guid ProductId, string ProductName, int Quantity, decimal PriceAtMoment);

public record OrderDto(
    Guid Id,
    string Status,
    decimal TotalPrice,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items);

