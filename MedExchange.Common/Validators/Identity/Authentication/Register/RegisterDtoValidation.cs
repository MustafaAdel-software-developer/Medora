namespace MedExchange.Common.Validators.Identity.Authentication.Register
{
    public class RegisterDtoValidation : BaseDtoValidator<RegisterDto>
    {
        public RegisterDtoValidation()
        {
            RuleFor(dto => dto.FirstName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.FirstName));

            RuleFor(dto => dto.LastName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LastName));

            RuleFor(dto => dto.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);

            RuleFor(dto => dto.PhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PhoneNumber))
                .Matches(@"^\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);

            RuleFor(dto => dto.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.DateOfBirth))
                .Must(BeAValidDateOfBirth).WithMessage(ValidationMessages.InvalidDateOfBirth);

            RuleFor(dto => dto.Gender)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Gender))
                .IsInEnum().WithMessage(ValidationMessages.InvalidGender);

            RuleFor(dto => dto.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Password))
                .MinimumLength(8).WithMessage(ValidationMessages.PasswordMustBeAtLeast8CharactersLong)
                .Must(ContainCharactersAndNumbers).WithMessage(ValidationMessages.ContainCharactersAndNumbers)
                .Must(ContainUpperCaseLetter).WithMessage(ValidationMessages.PasswordMustContainUpperCaseLetter)
                .Must(ContainLowerCaseLetter).WithMessage(ValidationMessages.PasswordMustContainLowerCaseLetter);

            RuleFor(dto => dto.ConfirmPassword)
                .Cascade(CascadeMode.Stop)
                .Equal(dto => dto.Password).WithMessage(ValidationMessages.PasswordsDoNotMatch);
        }

        private bool BeAValidDateOfBirth(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Today)
                return false;

            var minimumAge = 18;
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age))
                age--;
            return age >= minimumAge;
        }

        private bool ContainCharactersAndNumbers(string password)
        {
            return password.Any(char.IsLetter) && password.Any(char.IsDigit);
        }

        private bool ContainUpperCaseLetter(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Any(char.IsUpper);
        }

        private bool ContainLowerCaseLetter(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Any(char.IsLower);
        }
    }
}