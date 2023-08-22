namespace MedExchange.Common.Validators.SMSValidations
{
    public class SmsDataValidator : BaseDtoValidator<SmsData>
    {
        public SmsDataValidator()
        {
            RuleFor(dto => dto.ToPhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PhoneNumber))
                .Matches(@"^\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);
        }
    }
}