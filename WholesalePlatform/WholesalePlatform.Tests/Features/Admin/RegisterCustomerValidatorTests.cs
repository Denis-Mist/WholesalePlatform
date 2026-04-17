using FluentAssertions;
using WholesalePlatform.Application.Features.Admin;

namespace WholesalePlatform.Tests.Features.Admin;

public class RegisterCustomerValidatorTests
{
    private readonly RegisterCustomerValidator _validator = new();

    // Проверяет, что валидатор пропускает команду с корректным email, именем и адресом
    [Fact]
    public async Task Validate_ValidCommand_Passes()
    {
        var result = await _validator.ValidateAsync(new RegisterCustomerCommand(
            "customer@test.com", "Company Ltd", "123 Main St", Array.Empty<string>()));
        result.IsValid.Should().BeTrue();
    }

    // Проверяет, что валидатор отклоняет пустой/невалидный email, пустое имя и пустой адрес
    [Theory]
    [InlineData("", "Name", "Addr")]          // пустой email
    [InlineData("not-email", "Name", "Addr")] // невалидный email
    [InlineData("a@b.com", "", "Addr")]       // пустое имя
    [InlineData("a@b.com", "Name", "")]       // пустой адрес
    public async Task Validate_InvalidCommand_Fails(string email, string name, string address)
    {
        var result = await _validator.ValidateAsync(new RegisterCustomerCommand(
            email, name, address, Array.Empty<string>()));
        result.IsValid.Should().BeFalse();
    }
}
