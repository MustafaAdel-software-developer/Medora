namespace MedExchange.BAL.Domains.PaymentLinks.Validators
{
    public class SendPaymentLinkByEmailDtoValidator : AbstractValidator<SendPaymentLinkByEmailDto>
    {
        public SendPaymentLinkByEmailDtoValidator()
        {

            RuleFor(dto => dto.UserName)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.UserName))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.UserName));

            RuleFor(dto => dto.Email)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);
        }
    }
}
