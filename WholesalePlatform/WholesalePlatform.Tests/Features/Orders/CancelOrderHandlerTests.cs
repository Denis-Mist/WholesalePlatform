using FluentAssertions;
using Moq;
using WholesalePlatform.Application.Features.Orders;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Tests.Helpers;

namespace WholesalePlatform.Tests.Features.Orders;

public class CancelOrderHandlerTests
{
    private readonly Guid _customerId = Guid.NewGuid();

    // Проверяет, что отмена заказа переводит его в статус Cancelled и возвращает остаток товара на склад
    [Fact]
    public async Task Handle_NewOrder_CancelsAndRestoresStock()
    {
        // Arrange
        var product = new Product { Id = Guid.NewGuid(), Name = "P", Price = 10m, StockQuantity = 7 };
        var order = new Order { Id = Guid.NewGuid(), CustomerId = _customerId, Status = OrderStatus.New };
        var item = new OrderItem { Id = Guid.NewGuid(), OrderId = order.Id, ProductId = product.Id, Quantity = 3, PriceAtMoment = 10m };

        var orderRepo = MockRepositoryHelper.Create<Order>(new List<Order> { order });
        var itemRepo = MockRepositoryHelper.Create<OrderItem>(new List<OrderItem> { item });
        var productRepo = MockRepositoryHelper.Create<Product>(new List<Product> { product });

        var uow = new UnitOfWorkBuilder()
            .WithRepository(orderRepo)
            .WithRepository(itemRepo)
            .WithRepository(productRepo)
            .WithSaveChanges()
            .Build();

        var handler = new CancelOrderHandler(uow);

        // Act
        await handler.Handle(new CancelOrderCommand(_customerId, order.Id), default);

        // Assert
        order.Status.Should().Be(OrderStatus.Cancelled);
        product.StockQuantity.Should().Be(10); // 7 + 3
    }

    // Проверяет, что попытка отменить несуществующий заказ выбрасывает KeyNotFoundException
    [Fact]
    public async Task Handle_OrderNotFound_ThrowsKeyNotFound()
    {
        // Arrange
        var orderRepo = MockRepositoryHelper.Create<Order>();
        var uow = new UnitOfWorkBuilder().WithRepository(orderRepo).Build();
        var handler = new CancelOrderHandler(uow);

        // Act
        var act = () => handler.Handle(new CancelOrderCommand(_customerId, Guid.NewGuid()), default);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("*Order not found*");
    }

    // Проверяет, что попытка отменить чужой заказ выбрасывает UnauthorizedAccessException
    [Fact]
    public async Task Handle_AnotherCustomersOrder_ThrowsUnauthorized()
    {
        // Arrange
        var order = new Order { Id = Guid.NewGuid(), CustomerId = Guid.NewGuid(), Status = OrderStatus.New };
        var orderRepo = MockRepositoryHelper.Create<Order>(new List<Order> { order });
        var uow = new UnitOfWorkBuilder().WithRepository(orderRepo).Build();
        var handler = new CancelOrderHandler(uow);

        // Act
        var act = () => handler.Handle(new CancelOrderCommand(_customerId, order.Id), default);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("*Not your order*");
    }

    // Проверяет, что попытка отменить оплаченный заказ выбрасывает InvalidOperationException
    [Fact]
    public async Task Handle_PaidOrder_ThrowsInvalidOperation()
    {
        // Arrange
        var order = new Order { Id = Guid.NewGuid(), CustomerId = _customerId, Status = OrderStatus.Paid };
        var orderRepo = MockRepositoryHelper.Create<Order>(new List<Order> { order });
        var uow = new UnitOfWorkBuilder().WithRepository(orderRepo).Build();
        var handler = new CancelOrderHandler(uow);

        // Act
        var act = () => handler.Handle(new CancelOrderCommand(_customerId, order.Id), default);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Paid order*");
    }

    // Проверяет, что повторная отмена уже отменённого заказа ничего не делает и не вызывает SaveChanges
    [Fact]
    public async Task Handle_AlreadyCancelledOrder_DoesNothing()
    {
        // Arrange
        var order = new Order { Id = Guid.NewGuid(), CustomerId = _customerId, Status = OrderStatus.Cancelled };
        var orderRepo = MockRepositoryHelper.Create<Order>(new List<Order> { order });
        var itemRepo = MockRepositoryHelper.Create<OrderItem>();
        var productRepo = MockRepositoryHelper.Create<Product>();
        var uowBuilder = new UnitOfWorkBuilder()
            .WithRepository(orderRepo)
            .WithRepository(itemRepo)
            .WithRepository(productRepo);

        var handler = new CancelOrderHandler(uowBuilder.Build());

        // Act
        await handler.Handle(new CancelOrderCommand(_customerId, order.Id), default);

        // Assert — SaveChanges не вызывается
        uowBuilder.Mock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
