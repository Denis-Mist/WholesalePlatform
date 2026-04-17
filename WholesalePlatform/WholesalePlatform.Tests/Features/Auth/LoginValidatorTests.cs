using FluentAssertions;
using WholesalePlatform.Application.Features.Auth;

namespace WholesalePlatform.Tests.Features.Auth;

public class LoginValidatorTests
{
    private readonly LoginValidator _validator = new();

    // Проверяет, что валидатор пропускает корректные email и пароль достаточной длины
    [Theory]
    [InlineData("user@test.com", "password123")]
    [InlineData("a@b.co", "123456")]
    public async Task Validate_ValidCommand_Passes(string email, string password)
    {
        var result = await _validator.ValidateAsync(new LoginCommand(email, password));
        result.IsValid.Should().BeTrue();
    }

    // Проверяет, что валидатор отклоняет пустой email, невалидный email, пустой пароль и пароль короче 6 символов
    [Theory]
    [InlineData("", "password123")]       // пустой email
    [InlineData("not-an-email", "pass")]  // невалидный email
    [InlineData("user@test.com", "")]     // пустой пароль
    [InlineData("user@test.com", "123")]  // пароль < 6 символов
    public async Task Validate_InvalidCommand_Fails(string email, string password)
    {
        var result = await _validator.ValidateAsync(new LoginCommand(email, password));
        result.IsValid.Should().BeFalse();
    }
}
