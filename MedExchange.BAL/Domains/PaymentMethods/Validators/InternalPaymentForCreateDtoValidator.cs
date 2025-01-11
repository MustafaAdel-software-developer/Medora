namespace MedExchange.BAL.Domains.PaymentMethods.Validators
{
    public class InternalPaymentForCreateDtoValidator : AbstractValidator<InternalPaymentForCreateDto>
    {
        public InternalPaymentForCreateDtoValidator()
        {   //validate card number
            RuleFor(dto => dto.CardNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.CardNumber))
                .Must(BeValidCreditCardNumber)
                .WithMessage(ValidationMessages.MatchesPattern(ValidationMessages.CardNumber));
            //validate cvv
            RuleFor(dto => dto.Cvc)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.CVV))
                .Must(BeValidCVV).WithMessage(ValidationMessages.MatchesPattern(ValidationMessages.CVV));
            //validate name
            RuleFor(dto => dto.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.CardHolderName));
            //validate expiry month
            RuleFor(dto => dto.ExpiryMonth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ExpiryMonth))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.ExpiryMonth))
                .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12");
            //validate expiry year
            RuleFor(dto => dto.ExpiryYear)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ExpiryYear))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.ExpiryYear));
            //validate expiry date
            RuleFor(dto => new { dto.ExpiryMonth, dto.ExpiryYear })
                .Must(date => IsValidDate(date.ExpiryYear, date.ExpiryMonth))
                .WithMessage(ValidationMessages.FutureExpirationDate);
            //validate email
            RuleFor(dto => dto.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);

            //validate redirect url
            RuleFor(dto => dto.RedirectUrl)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.RedirectUrl))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.RedirectUrl))
                .Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute)).WithMessage(ValidationMessages.InvalidUrl);
        }

        // The Luhn algorithm to validate the credit card number
        private bool BeValidCreditCardNumber(string cardNumber)
        {
            if (!cardNumber.All(char.IsDigit))
                return false;

            int sum = 0;
            bool alternate = false;

            for (int i = cardNumber.Length - 1; i >= 0; i--)
            {
                int digit = int.Parse(cardNumber[i].ToString());

                if (alternate)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }

                sum += digit;
                alternate = !alternate;
            }

            return sum % 10 == 0;
        }

        private bool BeValidCVV(string cvv)
        {
            return cvv.All(char.IsDigit) && (cvv.Length == 3 || cvv.Length == 4);
        }

        private bool IsValidDate(long year, long month)
        {
            int day = 1;
            try
            {
                DateTime date = new DateTime((int)year, (int)month, day);
                return date > DateTime.UtcNow;
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }
    }
}