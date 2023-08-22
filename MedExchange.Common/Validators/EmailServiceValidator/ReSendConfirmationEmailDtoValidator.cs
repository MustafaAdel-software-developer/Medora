namespace MedExchange.Common.Validators.EmailServiceValidator
{
    public class ReSendConfirmationEmailDtoValidator : BaseDtoValidator<ReSendConfirmationEmailDto>
    {
        public ReSendConfirmationEmailDtoValidator()
        {
            RuleFor(dto => dto.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EmailAddress))
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);
        }
    }
}