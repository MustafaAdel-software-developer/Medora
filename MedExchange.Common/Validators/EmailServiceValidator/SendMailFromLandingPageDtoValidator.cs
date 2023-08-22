namespace MedExchange.Common.Validators.EmailServiceValidator
{
    public class SendMailFromLandingPageDtoValidator : BaseDtoValidator<SendMailFromLandingPageDto>
    {
        public SendMailFromLandingPageDtoValidator()
        {
            RuleFor(dto => dto.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EmailAddress))
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);
            RuleFor(dto => dto.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name));
        }
    }
}