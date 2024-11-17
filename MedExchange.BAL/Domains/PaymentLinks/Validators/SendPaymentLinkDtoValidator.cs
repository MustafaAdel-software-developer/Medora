namespace MedExchange.BAL.Domains.PaymentLinks.Validators
{
    public class SendPaymentLinkDtoValidator : AbstractValidator<SendPaymentLinkDto>
    {
        public SendPaymentLinkDtoValidator()
        {
            RuleFor(dto => dto.EmailData).SetValidator(new SendPaymentLinkByEmailDtoValidator()).When(dto => dto.MessageOptions == MessageOptions.Email || dto.MessageOptions == MessageOptions.Both);
            RuleFor(dto => dto.SMSData).SetValidator(new SmsDataValidator()).When(dto => dto.MessageOptions == MessageOptions.SMS || dto.MessageOptions == MessageOptions.Both);
            RuleFor(dto => dto.MessageOptions)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.MessageOptions))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.MessageOptions));
        }
    }
}
