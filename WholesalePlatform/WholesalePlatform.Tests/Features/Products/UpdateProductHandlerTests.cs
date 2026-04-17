using FluentAssertions;
using Moq;
using WholesalePlatform.Application.Features.Products;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Tests.Helpers;

namespace WholesalePlatform.Tests.Features.Products;

public class UpdateProductHandlerTests
{
    // Проверяет, что поля существующего продукта (Name, Price, StockQuantity) обновляются корректно
    [Fact]
    public async Task Handle_ExistingProduct_UpdatesFields()
    {
        // Arrange
        var product = new Product { Id = Guid.NewGuid(), Name = "Old", Price = 1m, StockQuantity = 5 };
        var productRepo = MockRepositoryHelper.Create<Product>(new List<Product> { product });
        var uow = new UnitOfWorkBuilder()
            .WithRepository(productRepo)
            .WithSaveChanges()
            .Build();

        var handler = new UpdateProductHandler(uow);

        // Act
        await handler.Handle(new UpdateProductCommand(product.Id, "New Name", 19.99m, 50), default);

        // Assert
        product.Name.Should().Be("New Name");
        product.Price.Should().Be(19.99m);
        product.StockQuantity.Should().Be(50);
        productRepo.Verify(r => r.Update(product), Times.Once);
    }

    // Проверяет, что при попытке обновить несуществующий продукт выбрасывается KeyNotFoundException
    [Fact]
    public async Task Handle_ProductNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var productRepo = MockRepositoryHelper.Create<Product>();
        var uow = new UnitOfWorkBuilder().WithRepository(productRepo).Build();
        var handler = new UpdateProductHandler(uow);

        // Act
        var act = () => handler.Handle(new UpdateProductCommand(Guid.NewGuid(), "X", 1m, 1), default);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("*Product not found*");
    }
}
