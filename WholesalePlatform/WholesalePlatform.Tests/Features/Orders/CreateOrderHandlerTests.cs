using FluentAssertions;
using Moq;
using WholesalePlatform.Application.Features.Orders;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Tests.Helpers;

namespace WholesalePlatform.Tests.Features.Orders;

public class CreateOrderHandlerTests
{
    private readonly Guid _customerId = Guid.NewGuid();

    private Product MakeProduct(decimal price, int stock) =>
        new() { Id = Guid.NewGuid(), Name = "P", Price = price, StockQuantity = stock };

    // Проверяет, что TotalPrice заказа рассчитывается как сумма (цена × количество) по всем позициям
    [Fact]
    public async Task Handle_TotalPriceCalculatedCorrectly()
    {
        // Arrange
        var p1 = MakeProduct(10m, 10);
        var p2 = MakeProduct(5m, 10);
        var orders = new List<Order>();

        var productRepo = MockRepositoryHelper.Create(new List<Product> { p1, p2 });
        var orderRepo = MockRepositoryHelper.Create(orders);
        var itemRepo = MockRepositoryHelper.Create<OrderItem>();

        var uow = new UnitOfWorkBuilder()
            .WithRepository(productRepo)
            .WithRepository(orderRepo)
            .WithRepository(itemRepo)
            .WithSaveChanges()
            .Build();

        var handler = new CreateOrderHandler(uow);
        var command = new CreateOrderCommand(_customerId, new[]
        {
            new CreateOrderItemRequest(p1.Id, 2), // 20
            new CreateOrderItemRequest(p2.Id, 4)  // 20
        });

        // Act
        await handler.Handle(command, default);

        // Assert
        orders.Single().TotalPrice.Should().Be(40m);
    }

    // Проверяет, что заказ без позиций выбрасывает InvalidOperationException
    [Fact]
    public async Task Handle_EmptyItems_ThrowsInvalidOperation()
    {
        // Arrange
        var productRepo = MockRepositoryHelper.Create<Product>();
        var uow = new UnitOfWorkBuilder().WithRepository(productRepo).Build();
        var handler = new CreateOrderHandler(uow);

        // Act
        var act = () => handler.Handle(new CreateOrderCommand(_customerId, Array.Empty<CreateOrderItemRequest>()), default);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*items*");
    }

    // Проверяет, что заказ с несуществующим ProductId выбрасывает KeyNotFoundException
    [Fact]
    public async Task Handle_ProductNotFound_ThrowsKeyNotFound()
    {
        // Arrange
        var productRepo = MockRepositoryHelper.Create<Product>(); // пустой список
        var uow = new UnitOfWorkBuilder().WithRepository(productRepo).Build();
        var handler = new CreateOrderHandler(uow);

        var command = new CreateOrderCommand(_customerId, new[]
        {
            new CreateOrderItemRequest(Guid.NewGuid(), 1)
        });

        // Act
        var act = () => handler.Handle(command, default);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("*not found*");
    }

    // Проверяет, что при недостаточном остатке товара выбрасывается InvalidOperationException
    [Fact]
    public async Task Handle_InsufficientStock_ThrowsInvalidOperation()
    {
        // Arrange
        var product = MakeProduct(10m, 2); // только 2 в наличии
        var productRepo = MockRepositoryHelper.Create(new List<Product> { product });
        var uow = new UnitOfWorkBuilder().WithRepository(productRepo).Build();
        var handler = new CreateOrderHandler(uow);

        var command = new CreateOrderCommand(_customerId, new[]
        {
            new CreateOrderItemRequest(product.Id, 5) // запрашиваем 5
        });

        // Act
        var act = () => handler.Handle(command, default);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*stock*");
    }

    // Проверяет, что количество 0 в позиции заказа выбрасывает InvalidOperationException
    [Fact]
    public async Task Handle_ZeroQuantity_ThrowsInvalidOperation()
    {
        // Arrange
        var product = MakeProduct(10m, 10);
        var productRepo = MockRepositoryHelper.Create(new List<Product> { product });
        var uow = new UnitOfWorkBuilder().WithRepository(productRepo).Build();
        var handler = new CreateOrderHandler(uow);

        var command = new CreateOrderCommand(_customerId, new[]
        {
            new CreateOrderItemRequest(product.Id, 0)
        });

        // Act
        var act = () => handler.Handle(command, default);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Quantity*");
    }
}
