namespace MedExchange.Common.Validators.Identity.Authentication.Register
{
    public class VerifyPhoneNumbersDtoValidator : BaseDtoValidator<VerifyPhoneNumbersDto>
    {
        public VerifyPhoneNumbersDtoValidator()
        {
            RuleFor(dto => dto.PhoneNumber)
              .Cascade(CascadeMode.Stop)
              .NotEmpty()
              .WithMessage(ValidationMessages.Required(ValidationMessages.PhoneNumber))
              .Matches(@"^\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
              .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);

            RuleFor(dto => dto.ConfirmationCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required(ValidationMessages.ConfirmationCode));
        }
    }
}
