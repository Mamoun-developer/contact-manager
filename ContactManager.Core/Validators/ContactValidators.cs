using ContactManager.Core.DTOs;
using FluentValidation;

namespace ContactManager.Core.Validators;

public class CreateContactDtoValidator : AbstractValidator<CreateContactDto>
{
    public CreateContactDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100);

        RuleFor(x => x.JobTitle).MaximumLength(150);
        RuleFor(x => x.Company).MaximumLength(150);
        RuleFor(x => x.Notes).MaximumLength(2000);

        RuleForEach(x => x.Phones).SetValidator(new CreateContactPhoneDtoValidator());
        RuleForEach(x => x.Addresses).SetValidator(new CreateContactAddressDtoValidator());
        RuleForEach(x => x.SocialProfiles).SetValidator(new CreateSocialProfileDtoValidator());
    }
}

public class UpdateContactDtoValidator : AbstractValidator<UpdateContactDto>
{
    public UpdateContactDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100);

        RuleFor(x => x.JobTitle).MaximumLength(150);
        RuleFor(x => x.Company).MaximumLength(150);
        RuleFor(x => x.Notes).MaximumLength(2000);

        RuleForEach(x => x.Phones).SetValidator(new CreateContactPhoneDtoValidator());
        RuleForEach(x => x.Addresses).SetValidator(new CreateContactAddressDtoValidator());
        RuleForEach(x => x.SocialProfiles).SetValidator(new CreateSocialProfileDtoValidator());
    }
}

public class CreateContactPhoneDtoValidator : AbstractValidator<CreateContactPhoneDto>
{
    public CreateContactPhoneDtoValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(30);

        RuleFor(x => x.PhoneType).IsInEnum();
    }
}

public class CreateContactAddressDtoValidator : AbstractValidator<CreateContactAddressDto>
{
    public CreateContactAddressDtoValidator()
    {
        RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AddressType).IsInEnum();
    }
}

public class CreateSocialProfileDtoValidator : AbstractValidator<CreateSocialProfileDto>
{
    public CreateSocialProfileDtoValidator()
    {
        RuleFor(x => x.Platform).IsInEnum();
        RuleFor(x => x.ProfileUrl)
            .NotEmpty().WithMessage("Profile URL is required.")
            .MaximumLength(500)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("Profile URL must be a valid absolute URL.");
    }
}
