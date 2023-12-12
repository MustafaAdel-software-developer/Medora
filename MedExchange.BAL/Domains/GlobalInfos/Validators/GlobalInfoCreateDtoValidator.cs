namespace MedExchange.BAL.Domains.GlobalInfos.Validators
{
    public class GlobalInfoCreateDtoValidator : BaseDtoValidator<GlobalInfoCreateDto>
    {
        public GlobalInfoCreateDtoValidator()
        {
            RuleFor(c => c.PatientNoticeEmail).Cascade(CascadeMode.Stop)
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PatientNoticeEmail))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.PatientNoticeEmail));

            RuleFor(c => c.PracticeNoticeEmail).Cascade(CascadeMode.Stop)
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PatientNoticeEmail))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.PatientNoticeEmail));

            RuleFor(c => c.LegalEmail)
                .NotEmpty()
                .NotNull()
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);

            RuleFor(c => c.SupportEmail)
                .NotEmpty()
                .NotNull()
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);

            RuleFor(c => c.PracticeNoticeEmail)
                .NotEmpty()
                .NotNull()
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);

            RuleFor(c => c.CustomerAdvocacyPhoneNumber)
                .NotEmpty()
                .NotNull()
                .Matches(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);

            RuleFor(c => c.LegalPhoneNumber).NotEmpty().NotNull()
                .Matches(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);

            RuleFor(c => c.TechnicalSupportPhoneNumber)
                .NotEmpty()
                .NotNull()
                .Matches(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);

            RuleFor(c => c.SupportUrl).NotEmpty().NotNull()
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out var _)).WithMessage(ValidationMessages.InvalidUrl);

        }
    }
}
