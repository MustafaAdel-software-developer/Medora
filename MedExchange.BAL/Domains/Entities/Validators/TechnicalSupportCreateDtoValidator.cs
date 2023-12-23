namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class TechnicalSupportCreateDtoValidator : BaseDtoValidator<TechnicalSupportCreateDto>
    {
        public TechnicalSupportCreateDtoValidator()
        {
            RuleFor(c => c.TechnicalSupportPhoneNumber).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TechnicalSupportPhoneNumber))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TechnicalSupportPhoneNumber));

            RuleFor(c => c.TechnicalSupportEmail).Cascade(CascadeMode.Stop)
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TechnicalSupportEmail))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TechnicalSupportEmail));

            RuleFor(c => c.TechnicalSupportPhoneNumber).Cascade(CascadeMode.Stop)
                .Matches(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);
        }
    }
}