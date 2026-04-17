using FluentValidation;

namespace WholesalePlatform.Application.Features.Admin;

public sealed class UpdateCustomerValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LegalAddress).NotEmpty().MaximumLength(500);
        RuleForEach(x => x.PermissionNames).NotEmpty().MaximumLength(100);
    }
}

