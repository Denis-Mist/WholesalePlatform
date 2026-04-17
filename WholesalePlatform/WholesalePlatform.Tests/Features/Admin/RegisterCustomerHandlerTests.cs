using FluentAssertions;
using Moq;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Application.Features.Admin;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;
using WholesalePlatform.Tests.Helpers;

namespace WholesalePlatform.Tests.Features.Admin;

public class RegisterCustomerHandlerTests
{
    private readonly Mock<IPasswordService> _passwords = new();
    private readonly Mock<IEmailSender> _email = new();

    private RegisterCustomerHandler CreateHandler(IUnitOfWork uow) =>
        new(uow, _passwords.Object, _email.Object);


}
