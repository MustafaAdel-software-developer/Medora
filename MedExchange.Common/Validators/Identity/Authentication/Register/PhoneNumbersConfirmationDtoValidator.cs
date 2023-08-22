namespace MedExchange.Common.Validators.Identity.Authentication.Register
{
    public class PhoneNumbersConfirmationDtoValidator : BaseDtoValidator<PhoneNumbersConfirmationDto>
    {
        public PhoneNumbersConfirmationDtoValidator()
        {
            RuleFor(dto => dto.PhoneNumber)
              .Cascade(CascadeMode.Stop)
              .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PhoneNumber))
              .Matches(@"^\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
              .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);
        }
    }
}
