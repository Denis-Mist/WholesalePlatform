using FluentAssertions;
using WholesalePlatform.Application.Features.Products;

namespace WholesalePlatform.Tests.Features.Products;

public class CreateProductValidatorTests
{
    private readonly CreateProductValidator _validator = new();

    // Проверяет, что валидатор пропускает корректное название, положительную цену и ненулевой остаток
    [Fact]
    public async Task Validate_ValidCommand_Passes()
    {
        var result = await _validator.ValidateAsync(new CreateProductCommand("Widget", 9.99m, 10));
        result.IsValid.Should().BeTrue();
    }

    // Проверяет, что валидатор отклоняет пустое имя, нулевую/отрицательную цену и отрицательный остаток
    [Theory]
    [InlineData("", 10, 5)]       // пустое имя
    [InlineData("Widget", 0, 5)]  // цена = 0
    [InlineData("Widget", -1, 5)] // отрицательная цена
    [InlineData("Widget", 10, -1)] // отрицательный остаток
    public async Task Validate_InvalidCommand_Fails(string name, decimal price, int stock)
    {
        var result = await _validator.ValidateAsync(new CreateProductCommand(name, price, stock));
        result.IsValid.Should().BeFalse();
    }

    // Проверяет, что нулевой остаток (StockQuantity = 0) является допустимым значением
    [Fact]
    public async Task Validate_ZeroStock_Passes()
    {
        // Нулевой остаток допустим (товар ещё не поступил)
        var result = await _validator.ValidateAsync(new CreateProductCommand("Widget", 1m, 0));
        result.IsValid.Should().BeTrue();
    }
}
