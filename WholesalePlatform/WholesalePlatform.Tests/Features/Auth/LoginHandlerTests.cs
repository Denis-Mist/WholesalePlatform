using FluentAssertions;
using Moq;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Application.Features.Auth;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;
using WholesalePlatform.Tests.Helpers;

namespace WholesalePlatform.Tests.Features.Auth;

public class LoginHandlerTests
{
    private readonly Mock<IPasswordService> _passwords = new();
    private readonly Mock<IJwtTokenService> _jwt = new();

    private LoginHandler CreateHandler(IUnitOfWork uow) =>
        new(uow, _passwords.Object, _jwt.Object);


}
