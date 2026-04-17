using FluentValidation;

namespace WholesalePlatform.Application.Features.Admin;

public sealed class RegisterCustomerValidator : AbstractValidator<RegisterCustomerCommand>
{
    public RegisterCustomerValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LegalAddress).NotEmpty().MaximumLength(500);
        RuleForEach(x => x.PermissionNames).NotEmpty().MaximumLength(100);
    }
}

