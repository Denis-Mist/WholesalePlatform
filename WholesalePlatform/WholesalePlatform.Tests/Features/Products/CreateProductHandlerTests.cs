using FluentAssertions;
using Moq;
using WholesalePlatform.Application.Features.Products;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Tests.Helpers;

namespace WholesalePlatform.Tests.Features.Products;

public class CreateProductHandlerTests
{
    // Проверяет, что при валидной команде продукт добавляется в репозиторий и возвращается непустой Id
    [Fact]
    public async Task Handle_ValidCommand_CreatesProductAndReturnsId()
    {
        // Arrange
        var products = new List<Product>();
        var productRepo = MockRepositoryHelper.Create(products);
        var uow = new UnitOfWorkBuilder()
            .WithRepository(productRepo)
            .WithSaveChanges()
            .Build();

        var handler = new CreateProductHandler(uow);
        var command = new CreateProductCommand("Widget", 9.99m, 100);

        // Act
        var id = await handler.Handle(command, default);

        // Assert
        id.Should().NotBeEmpty();
        products.Should().ContainSingle(p => p.Name == "Widget" && p.Price == 9.99m && p.StockQuantity == 100);
        productRepo.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
    }

    // Проверяет, что SaveChangesAsync вызывается ровно один раз после создания продукта
    [Fact]
    public async Task Handle_ValidCommand_SavesChanges()
    {
        // Arrange
        var productRepo = MockRepositoryHelper.Create<Product>();
        var uowBuilder = new UnitOfWorkBuilder()
            .WithRepository(productRepo)
            .WithSaveChanges();

        var handler = new CreateProductHandler(uowBuilder.Build());

        // Act
        await handler.Handle(new CreateProductCommand("Test", 1m, 0), default);

        // Assert
        uowBuilder.Mock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
