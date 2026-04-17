using FluentAssertions;
using Moq;
using WholesalePlatform.Application.Features.Admin;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;
using WholesalePlatform.Tests.Helpers;

namespace WholesalePlatform.Tests.Features.Admin;

public class UpdateCustomerHandlerTests
{
    // Проверяет, что имя и адрес клиента обновляются, а старые разрешения заменяются новыми
    [Fact]
    public async Task Handle_ExistingCustomer_UpdatesNameAndAddress()
    {
        // Arrange
        var customer = new User
        {
            Id = Guid.NewGuid(),
            Name = "Old Name",
            LegalAddress = "Old Addr",
            Type = UserType.Customer
        };

        var permissions = new List<Permission>
        {
            new() { Id = Guid.NewGuid(), Name = "Products.View" }
        };
        var userPermissions = new List<UserPermission>();

        var userRepo = MockRepositoryHelper.Create<User>(new List<User> { customer });
        var permRepo = MockRepositoryHelper.Create(permissions);
        var upRepo = MockRepositoryHelper.Create(userPermissions);

        var uow = new UnitOfWorkBuilder()
            .WithRepository(userRepo)
            .WithRepository(permRepo)
            .WithRepository(upRepo)
            .WithSaveChanges()
            .Build();

        var handler = new UpdateCustomerHandler(uow);

        // Act
        await handler.Handle(new UpdateCustomerCommand(
            customer.Id, "New Name", "New Addr", new[] { "Products.View" }), default);

        // Assert
        customer.Name.Should().Be("New Name");
        customer.LegalAddress.Should().Be("New Addr");
        userPermissions.Should().ContainSingle(up => up.PermissionId == permissions[0].Id);
    }

    // Проверяет, что попытка обновить несуществующего клиента выбрасывает KeyNotFoundException
    [Fact]
    public async Task Handle_CustomerNotFound_ThrowsKeyNotFound()
    {
        // Arrange
        var userRepo = MockRepositoryHelper.Create<User>();
        var uow = new UnitOfWorkBuilder().WithRepository(userRepo).Build();
        var handler = new UpdateCustomerHandler(uow);

        // Act
        var act = () => handler.Handle(
            new UpdateCustomerCommand(Guid.NewGuid(), "N", "A", Array.Empty<string>()), default);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("*Customer not found*");
    }

    // Проверяет, что попытка обновить пользователя с типом Admin выбрасывает InvalidOperationException
    [Fact]
    public async Task Handle_AdminUser_ThrowsInvalidOperation()
    {
        // Arrange
        var admin = new User { Id = Guid.NewGuid(), Type = UserType.Admin };
        var userRepo = MockRepositoryHelper.Create<User>(new List<User> { admin });
        var uow = new UnitOfWorkBuilder().WithRepository(userRepo).Build();
        var handler = new UpdateCustomerHandler(uow);

        // Act
        var act = () => handler.Handle(
            new UpdateCustomerCommand(admin.Id, "N", "A", Array.Empty<string>()), default);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*not a customer*");
    }
}
